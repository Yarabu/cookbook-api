using Domain.Recipes;
using Domain.Tags;

namespace Application.Recipes.Exceptions;

public abstract class RecipeException(RecipeId recipeId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RecipeId RecipeId { get; } = recipeId;
}

public class RecipeAlreadyExistsException(RecipeId recipeId)
    : RecipeException(recipeId, $"Recipe already exists under id {recipeId}");

public class RecipeNotFoundException(RecipeId recipeId)
    : RecipeException(recipeId, $"Recipe not found under id {recipeId}");

public class RecipeTagsNotFoundException(RecipeId recipeId, IReadOnlyCollection<TagId> missingTagIds)
    : RecipeException(recipeId, $"Tags not found: {string.Join(", ", missingTagIds)}")
{
    public IReadOnlyCollection<TagId> MissingTagIds { get; } = missingTagIds;
}

public class RecipeUnhandledException(RecipeId recipeId, Exception? innerException = null)
    : RecipeException(recipeId, "Unexpected error occurred", innerException);