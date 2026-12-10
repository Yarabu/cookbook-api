using Domain.Recipes;

namespace Api.Dtos;

public record RecipeAttributesDto(int? CookingTimeMinutes, int? Servings, int? Calories)
{
    public static RecipeAttributesDto FromDomainModel(RecipeAttributes attributes) =>
        new(attributes.CookingTimeMinutes, attributes.Servings, attributes.Calories);
}

public record RecipeDto(
    Guid Id,
    string Title,
    string Description,
    RecipeAttributesDto Attributes,
    IReadOnlyList<TagDto> Tags,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static RecipeDto FromDomainModel(Recipe recipe) => new(
        recipe.Id.Value,
        recipe.Title,
        recipe.Description,
        RecipeAttributesDto.FromDomainModel(recipe.Attributes),
        recipe.RecipeTags?
            .Where(rt => rt.Tag != null)
            .Select(rt => TagDto.FromDomainModel(rt.Tag!))
            .ToList() ?? [],
        recipe.CreatedAt,
        recipe.UpdatedAt);
}

public record CreateRecipeDto(
    string Title,
    string Description,
    RecipeAttributesDto? Attributes,
    IReadOnlyCollection<Guid>? TagIds);
    
public record UpdateRecipeDto(
    string Title,
    string Description,
    RecipeAttributesDto? Attributes,
    IReadOnlyCollection<Guid>? TagIds);
    
public record RecipeImageDto(Guid Id, Guid RecipeId, string OriginalName, string FilePath)
{
    public static RecipeImageDto FromDomainModel(RecipeImage image) =>
        new(image.Id.Value, image.RecipeId.Value, image.OriginalName, image.FilePath);
}