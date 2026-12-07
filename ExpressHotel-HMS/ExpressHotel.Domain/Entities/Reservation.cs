using ExpressHotel.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class Reservation
{
    [Key]
    [Required]
    public Guid Id { get; set; }

    private DateTime _checkInDate;

    [Required]
    public DateTime CheckInDate
    {
        get => _checkInDate;
        set
        {
            if (value >= DateTime.Today)
                _checkInDate = value;
            else
                throw new InvalidOperationException();
        }
    }

    private DateTime _checkOutDate;

    public DateTime CheckOutDate
    {
        get => _checkOutDate;
        set
        {
            if (value > _checkInDate)
                _checkOutDate = value;
            else
                throw new InvalidOperationException();
        }
    }

    [Required]
    public string GuestUserId { get; set; } = null!;

    public ICollection<ReservationRoom> ReservationRooms { get; set; } = null!;
}