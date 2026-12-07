using ExpressHotel.Application.Contracts.ServiceContracts.Email;
using ExpressHotel.Application.Models.Email;
using MailKit;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Services
{
    public class SmtpClientWrapper : ISmtpClient
    {
        private readonly MailKit.Net.Smtp.SmtpClient _client = new();

        public async Task AuthenticateAsync(string username, string password) => await _client.AuthenticateAsync(username, password);

        public async Task ConnectAsync(string host, int port, bool useSsl) => await _client.ConnectAsync(host, port, useSsl);

        public async Task DisconnectAsync(bool quit) => await _client.DisconnectAsync(quit);

        public async Task SendAsync(string from, SendEmailRequest request)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(from));
            email.To.Add(MailboxAddress.Parse(request.to.Trim()));
            email.Subject = string.IsNullOrEmpty(request.subject) ? string.Empty : request.subject.Trim();
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = request.body };
            
            await _client.SendAsync(email);
        }

        public void Dispose() => _client.Dispose();
    }
}
