using Application.Common.Interfaces.Repositories;
using Domain.Recipes;

namespace Infrastructure.Persistence.Repositories;

public class RecipeImageRepository(ApplicationDbContext context) : IRecipeImageRepository
{
    public async Task<RecipeImage> Add(RecipeImage image, CancellationToken cancellationToken)
    {
        await context.RecipeImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }
}