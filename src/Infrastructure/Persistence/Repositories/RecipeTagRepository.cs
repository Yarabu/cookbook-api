using Application.Common.Interfaces.Repositories;
using Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecipeTagRepository(ApplicationDbContext context) : IRecipeTagRepository
{
    public async Task<IReadOnlyList<RecipeTag>> GetByRecipeId(RecipeId recipeId, CancellationToken cancellationToken)
    {
        return await context.RecipeTags
            .Where(x => x.RecipeId == recipeId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRange(IEnumerable<RecipeTag> recipeTags, CancellationToken cancellationToken)
    {
        await context.RecipeTags.AddRangeAsync(recipeTags, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRange(IEnumerable<RecipeTag> recipeTags, CancellationToken cancellationToken)
    {
        context.RecipeTags.RemoveRange(recipeTags);
        await context.SaveChangesAsync(cancellationToken);
    }
}