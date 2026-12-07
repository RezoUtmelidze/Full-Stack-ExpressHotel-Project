using ExpressHotel.Application.Abstractions;
using ExpressHotel.Application.Models.Reservation;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.RepositoryContracts
{
    public interface IReservationRepository : IRepository<Reservation>
    {
        //public Task<IEnumerable<DtoReservationForGetting>> GetAllByFilterAsync(DtoFrontRequest request, string[] filter)
    }
}
