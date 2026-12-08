namespace Domain.Recipes;

public class Recipe
{
    public RecipeId Id { get; }
    public string Title { get; private set; }           
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }  
    public RecipeAttributes Attributes { get; private set; }

    public ICollection<RecipeTag>? RecipeTags { get; } = null;
    public ICollection<RecipeImage>? Images { get; } = null;

    private Recipe(
        RecipeId id,
        string title,
        string description,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Attributes = RecipeAttributes.Empty();
    }

    public static Recipe New(
        RecipeId id,
        string title,
        string description,
        RecipeAttributes? attributes)
        => new(id, title, description, DateTime.UtcNow, null)
        {
            Attributes = attributes ?? RecipeAttributes.Empty()
        };

    public void UpdateDetails(string title, string description, RecipeAttributes? attributes)
    {
        Title = title;
        Description = description;
        Attributes = attributes ?? RecipeAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}