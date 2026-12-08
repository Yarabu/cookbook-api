namespace Domain.Recipes;

public class RecipeImage
{
    public RecipeImageId Id { get; }
    public string OriginalName { get; } 
    public RecipeId RecipeId { get; } 

    public Recipe? Recipe { get; } = null;

    public string FilePath => $"{RecipeId}/{Id}{Path.GetExtension(OriginalName)}";

    private RecipeImage(RecipeImageId id, string originalName, RecipeId recipeId)
    {
        Id = id;
        OriginalName = originalName;
        RecipeId = recipeId;
    }

    public static RecipeImage New(RecipeImageId id, string originalName, RecipeId recipeId)
        => new(id, originalName, recipeId);
}