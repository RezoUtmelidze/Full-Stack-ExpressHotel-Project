using ExpressHotel.Application.Abstractions;
using ExpressHotel.Application.Models.Reservation;
using ExpressHotel.Application.Models.Wrappings;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IReservationService : IEntityService<DtoReservationForGetting, DtoBookingRequest, DtoReservationForUpdating>
    {
        Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByHotelAsync(DtoFrontRequest request, Guid hotelId);
        Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByRoomAsync(DtoFrontRequest request, Guid roomId);
        Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByGuestAsync(DtoFrontRequest request, string guestUserId);
        Task<DtoFrontResponse<DtoReservationForGetting>> GetAllByDateAsync(DtoFrontRequest request, DateTime? checkIn, DateTime? checkOut = null);
    }
}