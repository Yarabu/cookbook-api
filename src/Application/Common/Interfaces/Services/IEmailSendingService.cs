namespace Application.Common.Interfaces.Services;

public interface IEmailSendingService
{
    Task SendAsync(string subject, string body, CancellationToken cancellationToken);
}