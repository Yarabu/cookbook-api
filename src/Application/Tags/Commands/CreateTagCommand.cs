using Application.Common.Interfaces.Repositories;
using Application.Tags.Exceptions;
using Domain.Tags;
using LanguageExt;
using MediatR;

namespace Application.Tags.Commands;

public record CreateTagCommand : IRequest<Either<TagException, Tag>>
{
    public required string Name { get; init; }
}

public class CreateTagCommandHandler(ITagRepository tagRepository)
    : IRequestHandler<CreateTagCommand, Either<TagException, Tag>>
{
    public async Task<Either<TagException, Tag>> Handle(
        CreateTagCommand request,
        CancellationToken cancellationToken)
    {
        var existingTag = await tagRepository.GetByName(request.Name, cancellationToken);

        return await existingTag.MatchAsync(
            tag => new TagAlreadyExistsException(tag.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<TagException, Tag>> CreateEntity(
        CreateTagCommand request,
        CancellationToken cancellationToken)
    {
        var tagId = TagId.New();

        try
        {
            var tag = Tag.New(tagId, request.Name);
            return await tagRepository.Add(tag, cancellationToken);
        }
        catch (Exception exception)
        {
            return new TagUnhandledException(tagId, exception);
        }
    }
}