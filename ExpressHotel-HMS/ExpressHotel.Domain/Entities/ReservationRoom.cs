using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ExpressHotel.Domain.Entities
{
    public class ReservationRoom
    {
        [Required]
        public Guid ReservationId { get; set; }
        [Required]
        public Guid RoomId { get; set; }
        public Reservation Reservation { get; set; } = null!;
        public Room Room { get; set; } = null!;
    }
}
