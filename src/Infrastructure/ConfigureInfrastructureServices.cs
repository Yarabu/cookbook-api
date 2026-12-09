using Application.Common.Interfaces.Services;
using Application.Common.Settings;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(this IServiceCollection services, ApplicationSettings settings)
    {
        services.AddSingleton(settings);

        services.AddPersistenceServices(settings);

        services.AddScoped<IEmailSendingService, EmailSendingService>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
    }
}