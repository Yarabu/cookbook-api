using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Recipes.Exceptions;
using Domain.Recipes;
using Domain.Tags;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record CreateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }

    public int? CookingTimeMinutes { get; init; }
    public int? Servings { get; init; }
    public int? Calories { get; init; }

    public required IReadOnlyCollection<Guid> TagIds { get; init; }
}

public class CreateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    ITagRepository tagRepository,
    IRecipeTagRepository recipeTagRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var existingRecipe = await recipeRepository.GetByTitle(request.Title, cancellationToken);

        return await existingRecipe.MatchAsync(
            recipe => new RecipeAlreadyExistsException(recipe.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> CreateEntity(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var tagIds = request.TagIds
            .Distinct()
            .Select(id => new TagId(id))
            .ToList();

        var foundTags = await tagRepository.GetByIds(tagIds, cancellationToken);

        var missingTagIds = tagIds
            .Except(foundTags.Select(t => t.Id))
            .ToList();

        if (missingTagIds.Count > 0)
        {
            return new RecipeTagsNotFoundException(RecipeId.Empty(), missingTagIds);
        }

        var recipeId = RecipeId.New();

        try
        {
            var attributes = RecipeAttributes.New(
                request.CookingTimeMinutes,
                request.Servings,
                request.Calories);

            var recipe = Recipe.New(recipeId, request.Title, request.Description, attributes);
            await recipeRepository.Add(recipe, cancellationToken);

            var recipeTags = tagIds.Select(tagId => RecipeTag.New(recipeId, tagId));
            await recipeTagRepository.AddRange(recipeTags, cancellationToken);

            await emailSendingService.SendAsync(
                "New recipe created",
                $"Recipe '{recipe.Title}' was created",
                cancellationToken);

            var createdRecipe = await recipeRepository.GetById(recipeId, cancellationToken);

            return createdRecipe.Match<Either<RecipeException, Recipe>>(
                r => r,
                () => new RecipeNotFoundException(recipeId));
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(recipeId, exception);
        }
    }
}