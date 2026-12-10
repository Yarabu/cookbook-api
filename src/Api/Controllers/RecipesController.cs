using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Recipes.Commands;
using Domain.Recipes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("recipes")]
[ApiController]
public class RecipesController(ISender sender, IRecipeQueries recipeQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecipeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var recipes = await recipeQueries.GetAll(cancellationToken);
        return recipes.Select(RecipeDto.FromDomainModel).ToList();
    }

    [HttpGet("{recipeId:guid}")]
    public async Task<ActionResult<RecipeDto>> Get(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeQueries.GetById(new RecipeId(recipeId), cancellationToken);

        return recipe.Match<ActionResult<RecipeDto>>(
            r => RecipeDto.FromDomainModel(r),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RecipeDto>> Create(
        [FromBody] CreateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateRecipeCommand
        {
            Title = request.Title,
            Description = request.Description,
            CookingTimeMinutes = request.Attributes?.CookingTimeMinutes,
            Servings = request.Attributes?.Servings,
            Calories = request.Attributes?.Calories,
            TagIds = request.TagIds ?? [] 
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            recipe => CreatedAtAction(nameof(Get), new { recipeId = recipe.Id.Value }, RecipeDto.FromDomainModel(recipe)),
            error => error.ToObjectResult());
    }
    
    [HttpPut("{recipeId:guid}")]
    public async Task<ActionResult<RecipeDto>> Update(
        [FromRoute] Guid recipeId,
        [FromBody] UpdateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateRecipeCommand
        {
            RecipeId = recipeId,
            Title = request.Title,
            Description = request.Description,
            CookingTimeMinutes = request.Attributes?.CookingTimeMinutes,
            Servings = request.Attributes?.Servings,
            Calories = request.Attributes?.Calories,
            TagIds = request.TagIds ?? []
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            recipe => RecipeDto.FromDomainModel(recipe),
            error => error.ToObjectResult());
    }
    
    [HttpDelete("{recipeId:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRecipeCommand { RecipeId = recipeId };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }
 
    [HttpPost("{recipeId:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<RecipeImageDto>> UploadImage(
        [FromRoute] Guid recipeId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var command = new UploadRecipeImageCommand
        {
            RecipeId = recipeId,
            FileStream = stream,
            FileName = file.FileName
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<RecipeImageDto>>(
            image => StatusCode(StatusCodes.Status201Created, RecipeImageDto.FromDomainModel(image)),
            error => error.ToObjectResult());
    }
}