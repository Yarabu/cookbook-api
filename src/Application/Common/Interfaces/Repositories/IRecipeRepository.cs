using Domain.Recipes;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipeRepository
{
    Task<Option<Recipe>> GetById(RecipeId id, CancellationToken cancellationToken);

    Task<Option<Recipe>> GetByTitle(string title, CancellationToken cancellationToken);

    Task<Recipe> Add(Recipe recipe, CancellationToken cancellationToken);

    Task<Recipe> Update(Recipe recipe, CancellationToken cancellationToken);

    Task Delete(Recipe recipe, CancellationToken cancellationToken);
}