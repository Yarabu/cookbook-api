using Application.Tags.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class TagErrorFactory
{
    public static ObjectResult ToObjectResult(this TagException exception)
    {
        return new ObjectResult(exception.Message)
        {
            StatusCode = exception switch
            {
                TagAlreadyExistsException => StatusCodes.Status409Conflict,
                TagNotFoundException => StatusCodes.Status404NotFound,
                TagUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Tag error handler not implemented")
            }
        };
    }
}