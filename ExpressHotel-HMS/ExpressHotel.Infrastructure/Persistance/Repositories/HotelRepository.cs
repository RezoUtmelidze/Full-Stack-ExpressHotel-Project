using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Base;
using ExpressHotel.Infrastructure.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Repositories
{
    public class HotelRepository : BaseRepository<Hotel, ApplicationDbContext>, IHotelRepository
    {
        public HotelRepository(ApplicationDbContext context) : base(context)
        {
            
        }
    }
}
