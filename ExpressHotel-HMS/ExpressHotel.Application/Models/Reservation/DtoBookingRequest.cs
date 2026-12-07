using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Reservation
{
    public class DtoBookingRequest : DtoReservationForCreating
    {
        public Guid HotelId { get; set; }
        public int Nights { get; set; } = 1;
    }
}
