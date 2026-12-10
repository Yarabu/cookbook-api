using Domain.Tags;

namespace Api.Dtos;

public record TagDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static TagDto FromDomainModel(Tag tag) =>
        new(tag.Id.Value, tag.Name, tag.CreatedAt);
}

public record CreateTagDto(string Name);