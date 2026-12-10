using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Recipes.Exceptions;
using Domain.Recipes;
using Domain.Tags;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record UpdateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required Guid RecipeId { get; init; }

    public required string Title { get; init; }
    public required string Description { get; init; }
    public int? CookingTimeMinutes { get; init; }
    public int? Servings { get; init; }
    public int? Calories { get; init; }

    public required IReadOnlyCollection<Guid> TagIds { get; init; }
}

public class UpdateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    ITagRepository tagRepository,
    IRecipeTagRepository recipeTagRepository,
    ITransactionManager transactionManager)
    : IRequestHandler<UpdateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);

        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => UpdateEntity(r, request, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> UpdateEntity(
        Recipe recipe,
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeWithSameTitle = await recipeRepository.GetByTitle(request.Title, cancellationToken);

        if (recipeWithSameTitle.Exists(r => r.Id != recipe.Id))
        {
            return new RecipeAlreadyExistsException(recipe.Id);
        }

        var newTagIds = request.TagIds
            .Distinct()
            .Select(id => new TagId(id))
            .ToList();

        var foundTags = await tagRepository.GetByIds(newTagIds, cancellationToken);

        var missingTagIds = newTagIds
            .Except(foundTags.Select(t => t.Id))
            .ToList();

        if (missingTagIds.Count > 0)
        {
            return new RecipeTagsNotFoundException(recipe.Id, missingTagIds);
        }

        await using var transaction = await transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var attributes = RecipeAttributes.New(
                request.CookingTimeMinutes,
                request.Servings,
                request.Calories);

            recipe.UpdateDetails(request.Title, request.Description, attributes);
            await recipeRepository.Update(recipe, cancellationToken);

            var currentRecipeTags = await recipeTagRepository.GetByRecipeId(recipe.Id, cancellationToken);
            var currentTagIds = currentRecipeTags.Select(rt => rt.TagId).ToList();

            var toRemove = currentRecipeTags
                .Where(rt => !newTagIds.Contains(rt.TagId))
                .ToList();

            var toAdd = newTagIds
                .Where(tagId => !currentTagIds.Contains(tagId))
                .Select(tagId => RecipeTag.New(recipe.Id, tagId))
                .ToList();

            if (toRemove.Count > 0)
            {
                await recipeTagRepository.RemoveRange(toRemove, cancellationToken);
            }

            if (toAdd.Count > 0)
            {
                await recipeTagRepository.AddRange(toAdd, cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new RecipeUnhandledException(recipe.Id, exception);
        }

        var updatedRecipe = await recipeRepository.GetById(recipe.Id, cancellationToken);

        return updatedRecipe.Match<Either<RecipeException, Recipe>>(
            r => r,
            () => new RecipeNotFoundException(recipe.Id));
    }
}