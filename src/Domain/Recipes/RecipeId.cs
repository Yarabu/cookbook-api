namespace Domain.Recipes;

public record RecipeId(Guid Value)
{
    public static RecipeId Empty() => new(Guid.Empty);
    public static RecipeId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}