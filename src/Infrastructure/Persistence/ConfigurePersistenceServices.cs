using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, ApplicationSettings settings)
    {
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(settings.ConnectionStrings.DefaultConnection)
            .UseSnakeCaseNamingConvention());

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<ITransactionManager, TransactionManager>();

        AddRepositories(services);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<TagRepository>();
        services.AddScoped<ITagRepository>(provider => provider.GetRequiredService<TagRepository>());
        services.AddScoped<ITagQueries>(provider => provider.GetRequiredService<TagRepository>());

        services.AddScoped<RecipeRepository>();
        services.AddScoped<IRecipeRepository>(provider => provider.GetRequiredService<RecipeRepository>());
        services.AddScoped<IRecipeQueries>(provider => provider.GetRequiredService<RecipeRepository>());

        services.AddScoped<IRecipeTagRepository, RecipeTagRepository>();
        services.AddScoped<IRecipeImageRepository, RecipeImageRepository>();
    }
}