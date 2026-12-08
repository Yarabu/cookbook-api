using Domain.Tags;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ITagRepository
{
    Task<Option<Tag>> GetById(TagId id, CancellationToken cancellationToken);

    Task<Option<Tag>> GetByName(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<Tag>> GetByIds(IReadOnlyCollection<TagId> ids, CancellationToken cancellationToken);

    Task<Tag> Add(Tag tag, CancellationToken cancellationToken);
}