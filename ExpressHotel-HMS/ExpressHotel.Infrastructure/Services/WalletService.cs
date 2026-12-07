using ExpressHotel.Application.Contracts.ServiceContracts;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace ExpressHotel.Infrastructure.Services
{
    public class WalletService : IWalletService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public WalletService(UserManager<ApplicationUser> userManager) =>
            _userManager = userManager;

        public async Task<decimal> GetBudgetOfUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new BadRequestException("UserId is required");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            return user.Balance;
        }

        public async Task<bool> IsOverBudgetOfUserAsync(string userId, decimal amount)
        {
            if (string.IsNullOrEmpty(userId))
                throw new BadRequestException("User id is required");

            if (amount <= 0)
                throw new BadRequestException("Amount can't equal or less than 0");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            return user.Balance < amount;
        }

        public async Task FillUserBallanceAsync(string userId, decimal amount)
        {
            if (string.IsNullOrEmpty(userId))
                throw new BadRequestException("User id is required");

            if (amount <= 0)
                throw new BadRequestException("Amount can't equal or less than 0");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            user.Balance += amount;

            await _userManager.UpdateAsync(user);
        }
    }
}
