using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ExpressHotel.Application.Models.ReservationRoom
{
    public class DtoReservationRoom
    {
        public DtoReservationRoom(Guid reservationId, Guid roomId)
        {
            ReservationId = reservationId;
            RoomId = roomId;
        }
        public Guid ReservationId { get; set; }
        public Guid RoomId { get; set; }
    }
}
