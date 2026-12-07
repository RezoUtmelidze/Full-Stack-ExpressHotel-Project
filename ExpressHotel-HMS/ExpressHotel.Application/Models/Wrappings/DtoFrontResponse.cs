using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Wrappings
{
    public class DtoFrontResponse<T>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public IEnumerable<T> Items { get; set; } = null!;
    }
}
