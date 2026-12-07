using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Application.Services;
using ExpressHotel.Application.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpressHotel.API.Controllers
{
    [Route("api/Rooms")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly ILogger<RoomController> _logger;

        public RoomController(IRoomService roomService, ILogger<RoomController> logger)
        {
            _roomService = roomService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAll([FromQuery] DtoFrontRequest request)
        {
            _logger.LogInformation("Getting all rooms");
            var result = await _roomService.GetAllAsync(request);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpGet("hotelId")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAll(Guid hotelId)
        {
            _logger.LogInformation("Getting all rooms");
            var result = await _roomService.GetRoomsByHotelId(hotelId);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpGet("filter")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAllByFilter([FromQuery] DtoRoomFilter filter)
        {
            _logger.LogInformation("Getting rooms by filter: {From}-{To} ({Avaliable})",
                filter.From, filter.To, filter.Avaliable);
            var result = await _roomService.GetAllFilteredRoomsAsync(filter);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }



        [HttpGet("{roomId:guid}", Name = "GetRoomById")]
        [Authorize]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> Get(Guid roomId)
        {
            _logger.LogInformation("Getting room with id {RoomId}", roomId);
            var result = await _roomService.GetAsync(roomId);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }

        [HttpPut(Name = "UpdateRoom")]
        [Authorize(Roles = "manager")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status204NoContent)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> UpdateRoom(DtoRoomForUpdating model)
        {
            _logger.LogInformation("Updating room with id {RoomId}", model.Id);
            await _roomService.UpdateAsync(model);
            return NoContent();
        }

        [HttpDelete("{roomId:guid}")]
        [Authorize(Roles = "manager")]
        [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<APIResponse>(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> DeleteRoom(Guid roomId)
        {
            _logger.LogInformation("Deleting room with id {RoomId}", roomId);
            bool result = await _roomService.DeleteAsync(roomId);
            var response = APIResponseUtility.BuildAPIResponse(result);
            return Ok(response);
        }
    }
}
