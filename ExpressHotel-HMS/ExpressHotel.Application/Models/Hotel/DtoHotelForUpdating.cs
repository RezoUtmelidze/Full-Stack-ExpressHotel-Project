using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Hotel
{
    public class DtoHotelForUpdating
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Rating { get; set; }
        public string Address { get; set; } = null!;
    }
}
