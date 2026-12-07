using ExpressHotel.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;
using System.Text;

namespace ExpressHotel.Domain.Entities
{
    public class Room
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        private decimal _price = 0;
        [Required]
        public decimal Price { get => _price; set
            {
                if (value > 0) _price = value;
                else throw new InvalidOperationException();
            }
        }
        [Required]
        public Guid? HotelId { get; set; }
        public Hotel? Hotel { get; set; }
        public ICollection<ReservationRoom> ReservationRooms { get; set; } = null!;
    }
}
