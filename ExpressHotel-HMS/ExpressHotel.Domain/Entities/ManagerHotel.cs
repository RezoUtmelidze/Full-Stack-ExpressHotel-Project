using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ExpressHotel.Domain.Entities
{
    public class ManagerHotel
    {
        [Key]
        [Required]
        public string UserId { get; set; } = null!;
        public Guid? HotelId { get; set; }
        public Hotel? Hotel { get; set; }
    }
}
