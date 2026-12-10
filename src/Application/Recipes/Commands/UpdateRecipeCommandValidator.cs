using FluentValidation;

namespace Application.Recipes.Commands;

public class UpdateRecipeCommandValidator : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        RuleFor(x => x.RecipeId).NotEmpty();

        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);

        RuleFor(x => x.CookingTimeMinutes).GreaterThan(0);
        RuleFor(x => x.Servings).GreaterThan(0);
        RuleFor(x => x.Calories).GreaterThanOrEqualTo(0);

        RuleFor(x => x.TagIds).NotNull();
        RuleForEach(x => x.TagIds).NotEmpty();
    }
}