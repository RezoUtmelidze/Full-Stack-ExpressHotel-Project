using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Base;
using ExpressHotel.Infrastructure.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Repositories
{
    public class RoomRepository : BaseRepository<Room, ApplicationDbContext>, IRoomRepository
    {
        private readonly DbSet<Room> _set;
        public RoomRepository(ApplicationDbContext context) : base(context)
        {
            _set = context.Set<Room>();
        }

        public Task<IEnumerable<Room>> GetByIdsWithReservations(IEnumerable<Guid> ids)
        {
            if (ids == null) throw new ArgumentNullException(nameof(ids));
            IQueryable<Room> query = _set
                .AsNoTracking()
                .Include(r => r.ReservationRooms)
                .Where(r => ids.Contains(r.Id));
            return Task.FromResult(query.AsEnumerable());
        }

        public Task<IEnumerable<Room>> GetByHotelId(Guid hotelId)
        {
            var rooms = _set.Where(r => r.HotelId == hotelId);
            return Task.FromResult(rooms.AsEnumerable());
        }
    }
}
