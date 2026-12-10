using FluentValidation;

namespace Application.Recipes.Commands;

public class UploadRecipeImageCommandValidator : AbstractValidator<UploadRecipeImageCommand>
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public UploadRecipeImageCommandValidator()
    {
        RuleFor(x => x.RecipeId).NotEmpty();

        RuleFor(x => x.FileStream).NotNull();

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255)
            .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
            .WithMessage("Only .jpg, .jpeg, .png and .webp files are allowed");
    }
}