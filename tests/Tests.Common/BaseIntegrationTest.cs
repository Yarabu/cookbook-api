using System.Text.Json;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.Services;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebFactory>
{
    protected readonly HttpClient Client;

    protected readonly ApplicationDbContext Context;

    protected readonly InMemoryEmailSendingService EmailSendingService;

    protected readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        var scope = factory.Services.CreateScope();
        Context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Client = factory.CreateClient();
        EmailSendingService = factory.EmailSendingService;
    }

    protected async Task SaveChangesAsync()
    {
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}