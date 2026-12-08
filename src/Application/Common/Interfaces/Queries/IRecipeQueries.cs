using Domain.Recipes;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRecipeQueries
{
    Task<IReadOnlyList<Recipe>> GetAll(CancellationToken cancellationToken);

    Task<Option<Recipe>> GetById(RecipeId id, CancellationToken cancellationToken);
}