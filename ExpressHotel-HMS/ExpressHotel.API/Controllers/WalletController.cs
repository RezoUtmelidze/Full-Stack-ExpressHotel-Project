using AutoMapper;
using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Contracts.ServiceContracts.Security;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using System.Security.Claims;

namespace ExpressHotel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        IAuthenticationService _authenticationService;
        IWalletService _walletService;
        ILogger<WalletController> _logger;

        public WalletController(IAuthenticationService authenticationService, IWalletService walletService, ILogger<WalletController> logger)
        {
            _authenticationService = authenticationService;
            _walletService = walletService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetBallanceOfUser()
        {
            _logger.LogInformation("Getting user's ballance");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!await _authenticationService.IsEmailConfirmedAsync(userId))
                return Forbid();

            var result = await _walletService.GetBudgetOfUserAsync(userId);

            var response = APIResponseUtility.BuildAPIResponse(result);

            return Ok(response);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status204NoContent)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> FillBallance(decimal amount)
        {
            _logger.LogInformation("Filling user's account with ${Amount}", amount);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!await _authenticationService.IsEmailConfirmedAsync(userId))
                return Forbid();

            await _walletService.FillUserBallanceAsync(userId, amount);

            return NoContent();
        }
    }
}
