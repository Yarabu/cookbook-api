using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailSendingService(ILogger<EmailSendingService> logger) : IEmailSendingService
{
    public Task SendAsync(string subject, string body, CancellationToken cancellationToken)
    {
        logger.LogInformation("Email sent. Subject: {Subject}. Body: {Body}", subject, body);

        return Task.CompletedTask;
    }
}