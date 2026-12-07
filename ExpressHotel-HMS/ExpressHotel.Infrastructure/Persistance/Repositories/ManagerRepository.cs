using ExpressHotel.Application.Contracts.RepositoryContracts;
using ExpressHotel.Domain.Entities;
using ExpressHotel.Infrastructure.Base;
using ExpressHotel.Infrastructure.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Repositories
{
    public class ManagerRepository : BaseRepository<ManagerHotel, ApplicationDbContext>, IManagerRepository
    {
        public ManagerRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
