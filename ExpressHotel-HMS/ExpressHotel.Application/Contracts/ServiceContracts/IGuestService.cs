using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IGuestService
    {
        Task<bool> DeleteAsync(string guestUserId);
        Task UpdateGuestAsync(DtoRegistrationRequest request);
    }
}
