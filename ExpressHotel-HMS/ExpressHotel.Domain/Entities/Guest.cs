using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Domain.Entities
{
    public class Guest : Person
    {
        public string UserId { get; set; } = null!;
    }
}
