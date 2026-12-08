using Domain.Recipes;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipeTagRepository
{
    Task<IReadOnlyList<RecipeTag>> GetByRecipeId(RecipeId recipeId, CancellationToken cancellationToken);

    Task AddRange(IEnumerable<RecipeTag> recipeTags, CancellationToken cancellationToken);
    
    Task RemoveRange(IEnumerable<RecipeTag> recipeTags, CancellationToken cancellationToken);
}