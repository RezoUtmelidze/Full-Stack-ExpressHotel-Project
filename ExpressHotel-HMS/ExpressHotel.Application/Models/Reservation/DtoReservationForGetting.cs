using ExpressHotel.Application.Models.ReservationRoom;
using ExpressHotel.Application.Models.Room;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Reservation
{
    public class DtoReservationForGetting
    {
        public Guid? Id { get; set; }
        public Guid? HotelId { get; set; }
        public string GuestUserId { get; set; } = null!;
        public Guid? RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public ICollection<DtoReservationRoom>? DtoReservationRooms { get; set; }
    }
}