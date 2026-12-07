using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts
{
    public interface IWalletService
    {
        Task<decimal> GetBudgetOfUserAsync(string userId);
        Task<bool> IsOverBudgetOfUserAsync(string userId, decimal amount);
        Task FillUserBallanceAsync(string userId, decimal amount);
    }
}
