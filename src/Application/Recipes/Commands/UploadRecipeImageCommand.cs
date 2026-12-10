using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Recipes.Exceptions;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record UploadRecipeImageCommand : IRequest<Either<RecipeException, RecipeImage>>
{
    public required Guid RecipeId { get; init; }
    public required Stream FileStream { get; init; }
    public required string FileName { get; init; }
}

public class UploadRecipeImageCommandHandler(
    IRecipeRepository recipeRepository,
    IRecipeImageRepository recipeImageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadRecipeImageCommand, Either<RecipeException, RecipeImage>>
{
    public async Task<Either<RecipeException, RecipeImage>> Handle(
        UploadRecipeImageCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);

        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => SaveImage(r, request, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, RecipeImage>> SaveImage(
        Recipe recipe,
        UploadRecipeImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = RecipeImage.New(RecipeImageId.New(), request.FileName, recipe.Id);

            await fileStorage.SaveAsync(image.FilePath, request.FileStream, cancellationToken);

            return await recipeImageRepository.Add(image, cancellationToken);
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(recipe.Id, exception);
        }
    }
}