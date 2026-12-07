using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ExpressHotel.Infrastructure.Services
{
    // Manage Guest role on ApplicationUser and deletion guarded by reservation checks.
    public class GuestIdentityService : IGuestService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IReservationRepository _reservationRepository;
        private readonly string _guestRole = "guest";

        public GuestIdentityService(UserManager<ApplicationUser> userManager, IReservationRepository reservationRepository)
        {
            _userManager = userManager;
            _reservationRepository = reservationRepository;
        }

        public async Task<bool> DeleteAsync(string guestUserId)
        {
            if (string.IsNullOrWhiteSpace(guestUserId))
                throw new BadRequestException("Guest user id is required");

            var user = await _userManager.FindByIdAsync(guestUserId);
            if (user == null)
                return false;

            var (reservations, _) = await _reservationRepository.GetAllAsync(r => r.GuestUserId == guestUserId);
            var now = DateTime.UtcNow;
            if (reservations.Any(r => r.CheckOutDate >= now))
                throw new BadRequestException("Guest has active or future reservations and cannot be deleted");

            if (await _userManager.IsInRoleAsync(user, _guestRole))
                await _userManager.RemoveFromRoleAsync(user, _guestRole);

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new InternalServerException(result.Errors.FirstOrDefault()?.Description ?? "Failed to delete user");

            return true;
        }

        public async Task UpdateGuestAsync(DtoRegistrationRequest request)
        {
            if (request == null)
                throw new BadRequestException("Update request is required");

            ApplicationUser? user = null;
            if (!string.IsNullOrWhiteSpace(request.Email))
                user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null && !string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                user = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == request.PhoneNumber);
            }

            if (user == null)
                throw new NotFoundException("User not found");

            if (!string.IsNullOrWhiteSpace(request.Email) && user.Email != request.Email)
            {
                var token = await _userManager.GenerateChangeEmailTokenAsync(user, request.Email);
                var emailResult = await _userManager.ChangeEmailAsync(user, request.Email, token);
                if (!emailResult.Succeeded)
                    throw new BadRequestException(emailResult.Errors.First().Description);
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber) && user.PhoneNumber != request.PhoneNumber)
            {
                var setPhone = await _userManager.SetPhoneNumberAsync(user, request.PhoneNumber);
                if (!setPhone.Succeeded)
                    throw new BadRequestException(setPhone.Errors.First().Description);
            }
        }
    }
}
