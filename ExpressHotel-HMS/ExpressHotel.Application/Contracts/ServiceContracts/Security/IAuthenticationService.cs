using ExpressHotel.Application.Models.Authentication;
using ExpressHotel.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts.Security
{
    public interface IAuthenticationService
    {
        Task<string> RegisterManagerAsync(DtoRegistrationRequest request, string emailConfirmationUrl, Guid? hotelId = null);
        Task<string> RegisterGuestAsync(DtoRegistrationRequest request, string emailConfirmationUrl);
        Task<DtoLoginResponse> RotateRefreshTokenAsync(string refreshToken);
        Task<bool> IsEmailConfirmedAsync(string userId);
        Task<DtoLoginResponse> LoginAsync(DtoLoginRequest request);
        Task ConfirmEmailAsync(string userId, string token);
        Task ChangeEmailAndConfirmAsync(string userId, string emailConfirmationUrl, string newEmail);
    }
}
