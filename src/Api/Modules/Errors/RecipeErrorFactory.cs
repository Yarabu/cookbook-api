using Application.Recipes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RecipeErrorFactory
{
    public static ObjectResult ToObjectResult(this RecipeException exception)
    {
        if (exception is RecipeTagsNotFoundException tagsNotFound)
        {
            return new ObjectResult(new
            {
                message = tagsNotFound.Message,
                missingTagIds = tagsNotFound.MissingTagIds.Select(id => id.Value)
            })
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        return new ObjectResult(exception.Message)
        {
            StatusCode = exception switch
            {
                RecipeAlreadyExistsException => StatusCodes.Status409Conflict,
                RecipeNotFoundException => StatusCodes.Status404NotFound,
                RecipeUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Recipe error handler not implemented")
            }
        };
    }
}