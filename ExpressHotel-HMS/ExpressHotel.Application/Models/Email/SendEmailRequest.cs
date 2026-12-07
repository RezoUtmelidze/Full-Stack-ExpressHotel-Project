namespace ExpressHotel.Application.Models.Email
{
    public record SendEmailRequest(string to, string subject, string body);
}
