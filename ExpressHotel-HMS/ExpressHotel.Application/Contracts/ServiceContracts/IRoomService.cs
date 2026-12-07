using ExpressHotel.Application.Abstractions;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IRoomService : IEntityService<DtoRoomForGetting, DtoRoomForCreating, DtoRoomForUpdating>
    {
        Task<DtoFrontResponse<DtoRoomForGetting>> GetAllFilteredRoomsAsync(DtoRoomFilter filter);
        Task<DtoRoomForGetting> GetRoomUsingHotelId(Guid hotelId, Expression<Func<Room, bool>> predicate);
        Task<List<DtoRoomForGetting>> GetRoomsByHotelId(Guid hotelId);
    }
}
