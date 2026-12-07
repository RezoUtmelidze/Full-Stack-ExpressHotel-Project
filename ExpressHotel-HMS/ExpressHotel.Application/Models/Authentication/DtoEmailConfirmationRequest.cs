using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Authentication
{
    public class DtoEmailConfirmationRequest
    {
        public string UserId { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
