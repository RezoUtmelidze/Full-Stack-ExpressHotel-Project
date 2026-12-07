using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Authentication
{
    public class DtoLoginRequest
    {
        public string Alias { get; set; } = null!;
        public string Password { get; set; } = null;
    }
}
