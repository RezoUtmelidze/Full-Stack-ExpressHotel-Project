using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Models.Identity
{
    public class DtoRegistrationRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string UserName => FirstName + LastName;
        public string PersonalNumber { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Email { get; set; }
    }
}
