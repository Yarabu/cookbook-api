using Application.Common.Interfaces.Services;

namespace Tests.Common.Services;

public class InMemoryEmailSendingService : IEmailSendingService
{
    private readonly List<SentEmail> _sentEmails = [];

    public IReadOnlyList<SentEmail> SentEmails => _sentEmails;

    public Task SendAsync(string subject, string body, CancellationToken cancellationToken)
    {
        _sentEmails.Add(new SentEmail(subject, body));
        return Task.CompletedTask;
    }

    public void Clear() => _sentEmails.Clear();
}

public record SentEmail(string Subject, string Body);