using ExpressHotel.Application.Abstractions;
using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Room;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IHotelService : IEntityService<DtoHotel, DtoHotelForCreating, DtoHotelForUpdating>
    {
        Task<DtoRoomForGetting> GetRoomFromHotelAsync(Guid hotelId, Guid roomId);
        Task<List<DtoHotel>> GetHotelsByLocation(Location location);
    }
}
