using Domain.Recipes;

namespace Domain.Tags;

public class Tag
{
    public TagId Id { get; }
    public string Name { get; private set; } 
    public DateTime CreatedAt { get; }

    public ICollection<RecipeTag>? RecipeTags { get; } = null;

    private Tag(TagId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Tag New(TagId id, string name)
        => new(id, name, DateTime.UtcNow);
}