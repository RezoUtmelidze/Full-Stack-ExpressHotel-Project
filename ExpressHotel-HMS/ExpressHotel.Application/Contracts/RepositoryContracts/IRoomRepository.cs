using ExpressHotel.Application.Abstractions;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.RepositoryContracts
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetByIdsWithReservations(IEnumerable<Guid> ids);
        Task<IEnumerable<Room>> GetByHotelId(Guid hotelId);
    }
}
