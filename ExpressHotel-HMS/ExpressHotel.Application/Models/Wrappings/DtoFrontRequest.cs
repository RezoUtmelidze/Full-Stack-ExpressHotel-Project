using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Wrappings
{
    public class DtoFrontRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = null!;
        public bool Ascending { get; set; }
    }
}
