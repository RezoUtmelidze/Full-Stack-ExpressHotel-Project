using AutoMapper;
using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Contracts.ServiceContracts.Email;
using ExpressHotel.Application.Contracts.ServiceContracts.Security;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Authentication;
using ExpressHotel.Application.Models.Email;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Identity;
using ExpressHotel.Infrastructure.Persistance.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IManagerService _managerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly string _adminRole = "admin";
        private readonly string _managerRole = "manager";
        private readonly string _guestRole = "guest";
        private readonly string _emailConfirmationTitle = "Email Confirmation";

        public AuthenticationService(
            ApplicationDbContext context,
            IJwtTokenGenerator tokenGenerator,
            IEmailService emailService,
            IMapper mapper,
            IConfiguration configuration,
            IManagerService managerService,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _tokenGenerator = tokenGenerator;
            _emailService = emailService;
            _mapper = mapper;
            _configuration = configuration;
            _managerService = managerService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<DtoLoginResponse> LoginAsync(DtoLoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Alias);

            if (user == null)
                throw new BadRequestException("No user found with matching credentials");

            bool verifiedCredentials = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!verifiedCredentials)
                throw new BadRequestException("Username or password is incorrect");
            
            return await BuildTokenPairAsync(user);
        }

        public Task<string> RegisterGuestAsync(DtoRegistrationRequest request, string emailConfirmationUrl) =>
            RegisterUserAsync(request, _guestRole, emailConfirmationUrl);

        public Task<string> RegisterManagerAsync(DtoRegistrationRequest request, string emailConfirmationUrl, Guid? hotelId = null) =>
            RegisterUserAsync(request, _managerRole, emailConfirmationUrl, hotelId);

        public async Task<DtoLoginResponse> RotateRefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new BadRequestException("Refresh token is required");

            var hashedToken = Convert.ToHexString(Convert.FromBase64String(refreshToken));
            await using var transaction =
                await _context.Database.BeginTransactionAsync();
            var existingRefreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == hashedToken);
            
            if (existingRefreshToken == null)
                throw new NotFoundException("Refresh token not found");

            if (existingRefreshToken.ExpiresAt <= DateTime.UtcNow)
                throw new BadRequestException("The refresh token is expired");

            if (existingRefreshToken.RevokedAt != null)
                throw new UnauthorizedAccessException("Refresh token has already been used");

            var user = await _userManager.FindByIdAsync(existingRefreshToken.UserId);

            if (user == null)
                throw new InternalInvariantException("Refresh token cannot exist without an owner");

            var now = DateTime.UtcNow;
            var affectedRows = await _context.RefreshTokens.Where(r =>
            r.Id == existingRefreshToken.Id &&
            r.RevokedAt == null &&
            r.ExpiresAt > now)
                .ExecuteUpdateAsync(setter => setter.SetProperty(r => r.RevokedAt, now));
            
            if (affectedRows != 1)
                throw new UnauthorizedAccessException("Refresh token is no longer valid");

            var tokenPair = await BuildTokenPairAsync(user);
            await transaction.CommitAsync();

            return tokenPair;
        }

        public async Task<bool> IsEmailConfirmedAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            return user?.EmailConfirmed ?? false;
        }

        #region Helpers
        private async Task<DtoLoginResponse> BuildTokenPairAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _tokenGenerator.GenerateToken(user.Id, user.Email, roles);
            var tokenForRefreshToken = _tokenGenerator.GenerateRefreshToken();
            var refreshToken = new RefreshToken()
            {
                Token = Convert.ToHexString(Convert.FromBase64String(tokenForRefreshToken)),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"]))
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new DtoLoginResponse()
            {
                AccessToken = accessToken,
                RefreshToken = tokenForRefreshToken
            };
        }

        public async Task ConfirmEmailAsync(string userId, string encodedToken)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(encodedToken))
                throw new BadRequestException("User id and token are required");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                throw new BadRequestException(result.Errors.First().Description);
        }

        public async Task ChangeEmailAndConfirmAsync(string userId, string emailConfirmationUrl, string newEmail)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(emailConfirmationUrl) ||
                string.IsNullOrWhiteSpace(newEmail))
                throw new BadRequestException("User id, token and email are required");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            if (!string.IsNullOrEmpty(user.Email))
                throw new BadRequestException("User already has an email");

            var existingUser = await _userManager.FindByEmailAsync(newEmail);

            if (existingUser != null && await _userManager.IsEmailConfirmedAsync(existingUser))
                throw new BadRequestException("This email is already in use");

            user.Email = newEmail;
            user.EmailConfirmed = false;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new BadRequestException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            var confirmationUrl = BuildEmailConfirmationUrl(emailConfirmationUrl, userId, encodedToken);

            var emailResponse = await _emailService.SendEmailAsync(new SendEmailRequest(
                newEmail,
                _emailConfirmationTitle,
                EmailConfirmationBody(confirmationUrl)
                ));

            if (!emailResponse.success)
                throw new InternalServerException(emailResponse.error.Message);
        }

        private static string BuildEmailConfirmationUrl(string confirmationUrl, string userId, string encodedToken) => 
            $"{confirmationUrl}" +
            $"?userId={Uri.EscapeDataString(userId)}" +
            $"&token={Uri.EscapeDataString(encodedToken)}";

        private static string EmailConfirmationBody(string confirmationUrl) => $@"
            <h1>Email Confirmation</h1>
            <p>Your account has been created</p>
            <p>
                <a href=""{confirmationUrl}"">
                        Confirm Email
                </a>
            </p>";
        
        private async Task<string> RegisterUserAsync(
            DtoRegistrationRequest registrationRequest,
            string role,
            string? confirmationUrl = null,
            Guid? hotelId = null)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = _mapper.Map<ApplicationUser>(registrationRequest);
                user.EmailConfirmed = false;
                user.LockoutEnabled = true;
                user.LockoutEnd = DateTime.UtcNow.AddDays(-1);

                var result = await _userManager.CreateAsync(user, registrationRequest.Password);

                if (!result.Succeeded)
                    throw new BadRequestException(result.Errors.First().Description);

                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));

                await _userManager.AddToRoleAsync(user, role);

                if (role == _managerRole && hotelId is not null)
                {
                    await _managerService.AssignToHotelAsync(user.Id, hotelId.Value);
                }

                if (!string.IsNullOrWhiteSpace(user.Email))
                {
                    var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var encodedToken = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(confirmationToken));
                    var emailConfirmationUrl = BuildEmailConfirmationUrl(confirmationUrl, user.Id, encodedToken);

                    var emailResponse = await _emailService.SendEmailAsync(
                        new SendEmailRequest(user.Email,
                        _emailConfirmationTitle,
                        EmailConfirmationBody(emailConfirmationUrl)));

                    if (!emailResponse.success)
                        throw new InternalServerException(emailResponse.error.Message);
                }

                await transaction.CommitAsync();

                return user.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        #endregion
    }
}
