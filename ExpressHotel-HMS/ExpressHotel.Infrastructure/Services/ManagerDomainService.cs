using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ExpressHotel.Infrastructure.Services
{
    public class ManagerDomainService : IManagerService
    {
        private readonly IManagerRepository _managerRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManagerDomainService(IManagerRepository managerRepository, IHotelRepository hotelRepository, UserManager<ApplicationUser> userManager)
        {
            _managerRepository = managerRepository;
            _hotelRepository = hotelRepository;
            _userManager = userManager;
        }

        public async Task<bool> AssignToHotelAsync(string managerUserId, Guid hotelId)
        {
            if (string.IsNullOrWhiteSpace(managerUserId))
                throw new BadRequestException("Manager user id is required");
            if (hotelId == Guid.Empty)
                throw new BadRequestException("Hotel id is required");

            var hotelExists = await _hotelRepository.ExistsAsync(h => h.Id == hotelId);
            if (!hotelExists)
                throw new NotFoundException("Hotel not found");

            var existing = await _managerRepository.GetAsync(m => m.UserId == managerUserId);
            if (existing != null)
            {
                existing.HotelId = hotelId;
                _managerRepository.Update(existing);
            }
            else
            {
                await _managerRepository.AddAsync(new ManagerHotel { UserId = managerUserId, HotelId = hotelId });
            }

            await _managerRepository.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteManagerAsync(string managerUserId)
        {
            if (string.IsNullOrWhiteSpace(managerUserId))
                throw new BadRequestException("Manager user id is required");

            var manager = await _managerRepository.GetAsync(m => m.UserId == managerUserId);
            if (manager == null)
                return false;

            if (manager.HotelId.HasValue)
            {
                var (managers, _) = await _managerRepository.GetAllAsync(m => m.HotelId == manager.HotelId);
                if (managers.Count() <= 1)
                    throw new BadRequestException("Cannot delete the only manager of the hotel");
            }

            _managerRepository.Remove(manager);
            await _managerRepository.SaveAsync();
            return true;
        }

        public async Task UpdateManagerAsync(DtoRegistrationRequest model)
        {
            if (model == null)
                throw new BadRequestException("Update model is required");

            ApplicationUser user = null;
            if (!string.IsNullOrWhiteSpace(model.Email))
                user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null && !string.IsNullOrWhiteSpace(model.PhoneNumber))
                user = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);

            if (user == null)
                throw new NotFoundException("User not found");

            if (!string.IsNullOrWhiteSpace(model.Email) && user.Email != model.Email)
            {
                var token = await _userManager.GenerateChangeEmailTokenAsync(user, model.Email);
                var emailResult = await _userManager.ChangeEmailAsync(user, model.Email, token);
                if (!emailResult.Succeeded)
                    throw new BadRequestException(emailResult.Errors.First().Description);
                user.UserName = model.Email;
            }

            if (!string.IsNullOrWhiteSpace(model.PhoneNumber) && user.PhoneNumber != model.PhoneNumber)
            {
                var setPhone = await _userManager.SetPhoneNumberAsync(user, model.PhoneNumber);
                if (!setPhone.Succeeded)
                    throw new BadRequestException(setPhone.Errors.First().Description);
            }

            var claims = await _userManager.GetClaimsAsync(user);

            async Task upsertClaim(string type, string value)
            {
                var existing = claims.FirstOrDefault(c => c.Type == type);
                if (existing != null)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        await _userManager.RemoveClaimAsync(user, existing);
                    }
                    else if (existing.Value != value)
                    {
                        await _userManager.ReplaceClaimAsync(user, existing, new Claim(type, value));
                    }
                }
                else if (!string.IsNullOrWhiteSpace(value))
                {
                    await _userManager.AddClaimAsync(user, new Claim(type, value));
                }
            }

            await upsertClaim("first_name", model.FirstName);
            await upsertClaim("last_name", model.LastName);
            await upsertClaim("personal_number", model.PersonalNumber);

            await _userManager.UpdateAsync(user);
        }
    }
}
