using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts.Security
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(string userId, string? email, IEnumerable<string> roles);
        string GenerateRefreshToken();
    }
}
