using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Base;
using ExpressHotel.Infrastructure.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Repositories
{
    public class ReservationRepository : BaseRepository<Reservation, ApplicationDbContext>, IReservationRepository
    {
        public ReservationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
