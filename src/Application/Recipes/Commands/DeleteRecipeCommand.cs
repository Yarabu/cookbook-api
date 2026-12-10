using Application.Common.Interfaces.Repositories;
using Application.Recipes.Exceptions;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record DeleteRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required Guid RecipeId { get; init; }
}

public class DeleteRecipeCommandHandler(IRecipeRepository recipeRepository)
    : IRequestHandler<DeleteRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        DeleteRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);

        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => DeleteEntity(r, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> DeleteEntity(
        Recipe recipe,
        CancellationToken cancellationToken)
    {
        try
        {
            await recipeRepository.Delete(recipe, cancellationToken);
            return recipe;
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(recipe.Id, exception);
        }
    }
}