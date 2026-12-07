using ExpressHotel.Application.Models.Wrappings;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Room
{
    public class DtoRoomFilter
    {
        public DtoFrontRequest FrontRequest { get; set; } = null!;
        public string? HotelCountry { get; set; }
        public string? HotelCity { get; set; }
        public string? HotelAddress { get; set; }
        public decimal? From { get; set; }
        public decimal? To { get; set; }
        public int? HotelRating { get; set; }
        public bool Avaliable { get; set; }
    }
}
