namespace Appointments.App.Abstractions;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}
