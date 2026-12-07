namespace ExpressHotel.Application.Models.Email
{
    public record SendEmailResponse(bool success, string message, Exception? error = null);
}