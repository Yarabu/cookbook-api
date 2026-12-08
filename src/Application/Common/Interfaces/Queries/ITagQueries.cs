using Domain.Tags;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface ITagQueries
{
    Task<Option<Tag>> GetById(TagId id, CancellationToken cancellationToken);
}