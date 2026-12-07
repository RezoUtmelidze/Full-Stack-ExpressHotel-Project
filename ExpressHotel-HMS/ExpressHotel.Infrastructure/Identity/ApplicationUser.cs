using ExpressHotel.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public decimal Balance { get; set; } = 0;
    }
}
