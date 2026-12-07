using ExpressHotel.Application.Models.Email;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Application.Contracts.ServiceContracts.Email
{
    public interface ISmtpClient : IDisposable
    {
        Task AuthenticateAsync(string username, string password);
        Task ConnectAsync(string host, int port, bool useSsl);
        Task DisconnectAsync(bool quit);
        Task SendAsync(string from, SendEmailRequest request);
    }
}
