using Domain.Recipes;
using Domain.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RecipeTagConfiguration : IEntityTypeConfiguration<RecipeTag>
{
    public void Configure(EntityTypeBuilder<RecipeTag> builder)
    {
        builder.ToTable("recipe_tags");

        builder.HasKey(x => new { x.RecipeId, x.TagId });

        builder.Property(x => x.RecipeId)
            .HasConversion(x => x.Value, x => new RecipeId(x));

        builder.Property(x => x.TagId)
            .HasConversion(x => x.Value, x => new TagId(x));

        builder.HasOne(x => x.Recipe)
            .WithMany(x => x.RecipeTags)
            .HasForeignKey(x => x.RecipeId)
            .HasConstraintName("fk_recipe_tags_recipes_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Tag)
            .WithMany(x => x.RecipeTags)
            .HasForeignKey(x => x.TagId)
            .HasConstraintName("fk_recipe_tags_tags_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}