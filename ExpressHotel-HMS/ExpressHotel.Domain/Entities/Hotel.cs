using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpressHotel.Domain.Entities
{
    public class Hotel
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;
        private byte _rating = 1;
        public byte Rating { get => _rating; set
            {
                if (value >= 1 && value <= 5) _rating = value;
                else throw new InvalidOperationException();
            }}
        [MaxLength(255)]
        public string Country { get; set; } = null!;
        [MaxLength(255)]
        public string City { get; set; } = null!;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; } = null!;
        public ICollection<Room> Rooms { get; set; } = null!;
        public ICollection<ManagerHotel> Managers { get; set; } = null!;
    }
}
