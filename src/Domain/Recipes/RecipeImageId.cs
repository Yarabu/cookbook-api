namespace Domain.Recipes;

public record RecipeImageId(Guid Value)
{
    public static RecipeImageId Empty() => new(Guid.Empty);
    public static RecipeImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}