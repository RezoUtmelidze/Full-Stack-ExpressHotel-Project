using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Base;
using ExpressHotel.Infrastructure.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Repositories
{
    public class ReservationRoomRepository : BaseRepository<ReservationRoom, ApplicationDbContext>, IReservationRoomRepository
    {
        public ReservationRoomRepository(ApplicationDbContext context) : base(context)
        {
            
        }
    }
}
