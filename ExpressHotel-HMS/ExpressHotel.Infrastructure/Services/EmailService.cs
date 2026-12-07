using ExpressHotel.Application.Contracts.ServiceContracts.Email;
using ExpressHotel.Application.Exceptions;
using ExpressHotel.Application.Models.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace ExpressHotel.Infrastructure.Services
{
    public class EmailService(IConfiguration configuration, ISmtpClient client, ILogger<EmailService> logger) : IEmailService
    {
        public async Task<SendEmailResponse> SendEmailAsync(SendEmailRequest request)
        {
            try
            {
                logger.LogInformation($"Starting to send email to recepient: {request.to}");
                ValidateEmailAdress(request.to);
                logger.LogInformation($"Successfully validated recepient's email adress");

                var host = configuration["EmailSettings:SmtpServer"];
                var port = configuration["EmailSettings:Port"];
                logger.LogInformation($"Connecting to SMTP server: {host}:{port}");

                await client.ConnectAsync(
                    host: host,
                    port: int.Parse(port),
                    useSsl: bool.Parse(configuration["EmailSettings:UseSsl"])
                    );

                logger.LogInformation("Authenticating with SMTP server");
                await client.AuthenticateAsync(
                    username: configuration["EmailSettings:Username"],
                    password: configuration["EmailSettings:Password"]
                    );

                logger.LogInformation("Sending email to the recepient");
                await client.SendAsync(
                    from: configuration["EmailSettings:Sender"],
                    request
                    );

                string successMessage = $"Successfully sent the message to the recepient: {request.to}";
                return new SendEmailResponse(true, successMessage);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to send the message to {request.to}: {ex.Message}");
                return new SendEmailResponse(false, ex.Message, ex);
            }
            finally
            {
                try
                {
                    logger.LogInformation("Disconnecting from the server");
                    await client.DisconnectAsync(true);
                }
                catch (Exception disconnectException)
                {
                    logger.LogDebug(disconnectException, "SMTP cleanup failed after the send attempt");
                }
            }
        }

        private void ValidateEmailAdress(string adress)
        {
            if (string.IsNullOrWhiteSpace(adress))
                throw new BadRequestException("Email adress is required");
            try
            {
                var emailAdress = new MailAddress(adress);
                if (!emailAdress.Address.Contains('@') || !emailAdress.Address.Contains('.'))
                    throw new BadRequestException($"Invalid email adress format {adress}");
            }
            catch
            {
                throw new BadRequestException($"Invalid email adress {adress}");
            }
        }
    }
}
