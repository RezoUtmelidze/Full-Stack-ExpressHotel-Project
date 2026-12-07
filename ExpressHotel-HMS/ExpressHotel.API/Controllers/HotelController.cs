using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Application.Models.Reservation;
using ExpressHotel.Application.Models.Wrappings;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ExpressHotel.Application.Utility;
using HSC = System.Net.HttpStatusCode;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using ExpressHotel.Application.Models.Identity;
using Microsoft.AspNetCore.Authorization;

namespace ExpressHotel.API.Controllers
{
    [ApiController]
    [Route("api/Hotels")]
    public class HotelController : ControllerBase
    {
        private readonly IHotelService _hotelService;
        private readonly IRoomService _roomService;
        private readonly IReservationService _reservationService;
        private readonly IManagerService _managerService;
        private readonly ILogger<HotelController> _logger;
        private readonly Application.Contracts.ServiceContracts.Security.IAuthenticationService _authService;

        public HotelController(
            IHotelService hotelService,
            IRoomService roomService,
            IReservationService reservationService,
            IManagerService managerService,
            ILogger<HotelController> logger,
            Application.Contracts.ServiceContracts.Security.IAuthenticationService authService)
        {
            _hotelService = hotelService;
            _roomService = roomService;
            _reservationService = reservationService;
            _managerService = managerService;
            _logger = logger;
            _authService = authService;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAll(DtoFrontRequest request)
        {
            _logger.LogInformation("Getting all hotels");
            var result = await _hotelService.GetAllAsync(request);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpGet("location")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetHotelsByLocation([FromQuery] Location location)
        {
            _logger.LogInformation("Get hotels by location {Country},{City},{Adress}",
                location.Country, location.City, location.Adress);
            var result = await _hotelService.GetHotelsByLocation(location);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpGet("{hotelId:guid}", Name = "GetHotelById")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Get(Guid hotelId)
        {
            _logger.LogInformation("Getting hotel with id {HotelId}", hotelId);
            var result = await _hotelService.GetAsync(hotelId);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpPost("{hotelId:guid}/rooms")]
        [Authorize(Roles = "manager")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> CreateRoom(Guid hotelId, [FromBody] DtoRoomForCreating model)
        {
            _logger.LogInformation("Creating a room");
            model.HotelId = hotelId;
            var result = await _roomService.CreateAsync(model);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return CreatedAtAction(nameof(GetRoom), new { hotelId = hotelId, roomId = result }, response);
        }

        [HttpGet("{hotelId:guid}/rooms/{roomId:guid}")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetRoom(Guid hotelId, Guid roomId)
        {
            _logger.LogInformation("Getting a room by hotel id and id");
            var result = await _roomService.GetRoomUsingHotelId(hotelId, r => r.Id == roomId);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpPost("{hotelId:guid}/managers")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status204NoContent)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> AssignManagerToHotel(Guid hotelId, [FromBody] string managerUserId)
        {
            _logger.LogInformation("Assigning manager with id {ManagerUserId} to hotel with id {HotelId}",
                managerUserId, hotelId);
            await _managerService.AssignToHotelAsync(managerUserId, hotelId);
            return NoContent();
        }

        [HttpPost("{hotelId}/reservations")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> ReserveRoom(Guid hotelId, [FromBody] DtoBookingRequest model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            if (!await _authService.IsEmailConfirmedAsync(userId))
                return Forbid();

            _logger.LogInformation("Reserving a hotel with id {HotelId}", hotelId);
            await _reservationService.CreateAsync(model);
            return Ok(APIResponseUtility.BuildAPIResponse(true));
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Create(DtoHotelForCreating model)
        {
            _logger.LogInformation("Creating a room");
            var result = await _hotelService.CreateAsync(model);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return CreatedAtAction(nameof(Get), new { hotelId = result }, response);
        }

        [HttpPut]
        [Authorize(Roles = "admin")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status204NoContent)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Update(DtoHotelForUpdating model)
        {
            _logger.LogInformation("Creating a room");
            await _hotelService.UpdateAsync(model);
            return NoContent();
        }
    }
}
