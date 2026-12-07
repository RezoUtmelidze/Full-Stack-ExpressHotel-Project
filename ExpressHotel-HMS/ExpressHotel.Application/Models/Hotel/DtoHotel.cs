using ExpressHotel.Application.Models.Room;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Hotel
{
    public class DtoHotel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public byte? Rating { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public ICollection<DtoRoomForGetting>? DtoRooms { get; set; }
    }
}
