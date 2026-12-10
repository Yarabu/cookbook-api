using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Tags;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TagRepository(ApplicationDbContext context) : ITagRepository, ITagQueries
{
    public async Task<Option<Tag>> GetById(TagId id, CancellationToken cancellationToken)
    {
        var entity = await context.Tags
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option<Tag>.None : Option<Tag>.Some(entity);
    }
    
    public async Task<IReadOnlyList<Tag>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Tags
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Tag>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Tags
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity == null ? Option<Tag>.None : Option<Tag>.Some(entity);
    }

    public async Task<IReadOnlyList<Tag>> GetByIds(IReadOnlyCollection<TagId> ids, CancellationToken cancellationToken)
    {
        return await context.Tags
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Tag> Add(Tag tag, CancellationToken cancellationToken)
    {
        await context.Tags.AddAsync(tag, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return tag;
    }
}