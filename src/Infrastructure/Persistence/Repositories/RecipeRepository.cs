using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Recipes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecipeRepository(ApplicationDbContext context) : IRecipeRepository, IRecipeQueries
{
    public async Task<IReadOnlyList<Recipe>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Recipes
            .AsNoTracking()
            .Include(x => x.RecipeTags!)
                .ThenInclude(x => x.Tag)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Recipe>> GetById(RecipeId id, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .Include(x => x.RecipeTags!)
                .ThenInclude(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option<Recipe>.None : Option<Recipe>.Some(entity);
    }

    public async Task<Option<Recipe>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity == null ? Option<Recipe>.None : Option<Recipe>.Some(entity);
    }

    public async Task<Recipe> Add(Recipe recipe, CancellationToken cancellationToken)
    {
        await context.Recipes.AddAsync(recipe, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task<Recipe> Update(Recipe recipe, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task Delete(Recipe recipe, CancellationToken cancellationToken)
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(cancellationToken);
    }
}