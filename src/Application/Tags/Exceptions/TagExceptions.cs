using Domain.Tags;

namespace Application.Tags.Exceptions;

public abstract class TagException(TagId tagId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public TagId TagId { get; } = tagId;
}

public class TagAlreadyExistsException(TagId tagId)
    : TagException(tagId, $"Tag already exists under id {tagId}");

public class TagNotFoundException(TagId tagId)
    : TagException(tagId, $"Tag not found under id {tagId}");

public class TagUnhandledException(TagId tagId, Exception? innerException = null)
    : TagException(tagId, "Unexpected error occurred", innerException);