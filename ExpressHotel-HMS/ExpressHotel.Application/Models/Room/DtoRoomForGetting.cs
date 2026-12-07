using ExpressHotel.Application.Models.Hotel;
using ExpressHotel.Application.Models.Reservation;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace ExpressHotel.Application.Models.Room
{
    public class DtoRoomForGetting
    {
        public Guid Id { get; set; }
        public SqlMoney Price { get; set; }
        public Guid HotelId { get; set; }
        public DtoHotel? Hotel { get; set; }
        public ICollection<DtoReservationForGetting>? DtoReservations { get; set; }
    }
}
