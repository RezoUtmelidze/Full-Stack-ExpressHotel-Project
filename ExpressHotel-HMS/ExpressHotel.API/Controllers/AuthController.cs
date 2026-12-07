using ExpressHotel.Application.Contracts.ServiceContracts.Security;
using ExpressHotel.Application.Models.Authentication;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace ExpressHotel.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthenticationService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Login([FromBody] DtoLoginRequest request)
        {
            _logger.LogInformation("Logging in user");
            var tokens = await _authService.LoginAsync(request);
            var response = APIResponseUtility.BuildAPIResponse(tokens);
            return Ok(response);
        }

        [HttpPost("register")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Register([FromBody] DtoRegistrationRequest request, string role = "guest", Guid? hotelId = null)
        {
            _logger.LogInformation("Registering a {role}", role);

            var emailConfirmationUrl = BuildEmailConfirmationUrl(Request);
            string userId;
            if (role == "manager" && request.Email != null)
            {
                if (!User.IsInRole("admin"))
                    return Forbid();

                userId = await _authService.RegisterManagerAsync(request, emailConfirmationUrl, hotelId);
            }
            else
            {
                userId = await _authService.RegisterGuestAsync(request, emailConfirmationUrl);
            }
            var response = APIResponseUtility.BuildAPIResponse(userId);
            return Ok(response);
        }

        [HttpPost("rotate")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> RotateRefreshToken([FromBody] string refreshToken)
        {
            _logger.LogInformation("Rotating refresh token");
            var result = await _authService.RotateRefreshTokenAsync(refreshToken);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return response;
        }

        [HttpPost("confirm-email")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> ConfirmEmail([FromQuery] DtoEmailConfirmationRequest request)
        {
            _logger.LogInformation("Proceeding to confirm email");
            await _authService.ConfirmEmailAsync(request.UserId, request.Token);
            var response = APIResponseUtility.BuildAPIResponse("Successfully confirmed email");
            return Ok(response);
        }

        [HttpPut("change-email")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status204NoContent)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> ChangeAndConfirmEmail(string userId, string newEmail)
        {
            _logger.LogInformation("Proceeding to change email");
            var emailConfirmationUrl = BuildEmailConfirmationUrl(Request);
            await _authService.ChangeEmailAndConfirmAsync(userId, emailConfirmationUrl, newEmail);
            return NoContent();
        }

        private static string BuildEmailConfirmationUrl(HttpRequest request) =>
            $"{request.Scheme}://{request.Host}/api/auth/confirm-email";
    }
}
