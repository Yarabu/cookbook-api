namespace Domain.Recipes;
 
public class RecipeAttributes
{
    public int? CookingTimeMinutes { get; private set; } 
    public int? Servings { get; private set; }    
    public int? Calories { get; private set; }      

    private RecipeAttributes(int? cookingTimeMinutes, int? servings, int? calories)
    {
        CookingTimeMinutes = cookingTimeMinutes;
        Servings = servings;
        Calories = calories;
    }

    public static RecipeAttributes New(int? cookingTimeMinutes, int? servings, int? calories)
        => new(cookingTimeMinutes, servings, calories);

    public static RecipeAttributes Empty()
        => new(null, null, null);
}