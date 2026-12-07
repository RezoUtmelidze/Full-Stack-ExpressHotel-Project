using ExpressHotel.Application.Abstractions;
using ExpressHotel.Application.Models.Identity;
using ExpressHotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IManagerService
    {
        Task<bool> DeleteManagerAsync(string managerUserId);
        Task UpdateManagerAsync(DtoRegistrationRequest model);
        Task<bool> AssignToHotelAsync(string managerUserId, Guid hotelId);
    }
}
