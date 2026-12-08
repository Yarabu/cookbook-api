using Domain.Recipes;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipeImageRepository
{
    Task<RecipeImage> Add(RecipeImage image, CancellationToken cancellationToken);
}