using Domain.Recipes;

namespace Tests.Data.Recipes;

public static class RecipesData
{
    public static Recipe MainRecipe() => Recipe.New(
        RecipeId.New(),
        "Borscht",
        "Classic Ukrainian beet soup",
        RecipeAttributes.New(120, 6, 250));

    public static Recipe SecondRecipe() => Recipe.New(
        RecipeId.New(),
        "Varenyky",
        "Dumplings with potato filling",
        RecipeAttributes.New(60, 4, 300));
}