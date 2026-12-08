using Domain.Tags;

namespace Domain.Recipes;

public class RecipeTag
{
    public RecipeId RecipeId { get; }
    public TagId TagId { get; }

    public Recipe? Recipe { get; } = null;
    public Tag? Tag { get; } = null;

    private RecipeTag(RecipeId recipeId, TagId tagId)
    {
        RecipeId = recipeId;
        TagId = tagId;
    }

    public static RecipeTag New(RecipeId recipeId, TagId tagId)
        => new(recipeId, tagId);
}