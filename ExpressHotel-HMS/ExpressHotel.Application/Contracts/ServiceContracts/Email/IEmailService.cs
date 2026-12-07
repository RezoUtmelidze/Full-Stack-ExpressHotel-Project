using ExpressHotel.Application.Models.Email;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts.Email
{
    public interface IEmailService
    {
        Task<SendEmailResponse> SendEmailAsync(SendEmailRequest request);
    }
}
