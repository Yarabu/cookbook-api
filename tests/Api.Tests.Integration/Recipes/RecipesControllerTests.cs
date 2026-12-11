using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Recipes;
using Domain.Tags;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Recipes;
using Tests.Data.Tags;
using Xunit;

namespace Api.Tests.Integration.Recipes;

public class RecipesControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Tag _mainTag = TagsData.MainTag();
    private readonly Tag _secondTag = TagsData.SecondTag();
    private readonly Recipe _mainRecipe = RecipesData.MainRecipe();

    private record MissingTagsResponse(string Message, List<Guid> MissingTagIds);

    [Fact]
    public async Task ShouldGetAllRecipesWithTags()
    {
        // Act
        var response = await Client.GetAsync("recipes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var recipes = await response.Content.ReadFromJsonAsync<List<RecipeDto>>(JsonOptions);
        var recipe = recipes.Should().ContainSingle().Subject;

        recipe.Title.Should().Be(_mainRecipe.Title);
        recipe.Tags.Should().ContainSingle(t => t.Id == _mainTag.Id.Value);
    }

    [Fact]
    public async Task ShouldGetRecipeById()
    {
        // Arrange
        var recipeId = _mainRecipe.Id.Value;

        // Act
        var response = await Client.GetAsync($"recipes/{recipeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var recipe = await response.Content.ReadFromJsonAsync<RecipeDto>(JsonOptions);
        recipe!.Id.Should().Be(recipeId);
        recipe.Attributes.Servings.Should().Be(_mainRecipe.Attributes.Servings);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenRecipeDoesNotExist()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"recipes/{unknownId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateRecipe_LinkTags_AndSendNotification()
    {
        // Arrange
        var request = new CreateRecipeDto(
            "Pancakes",
            "Thin pancakes with milk",
            new RecipeAttributesDto(30, 2, 400),
            [_mainTag.Id.Value, _secondTag.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync("recipes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<RecipeDto>(JsonOptions);
        created!.Title.Should().Be(request.Title);
        created.Tags.Should().HaveCount(2);

        var recipeId = new RecipeId(created.Id);
        var dbRecipe = await Context.Recipes.AsNoTracking().FirstAsync(x => x.Id == recipeId);
        dbRecipe.Attributes.CookingTimeMinutes.Should().Be(30);

        var dbTagIds = await Context.RecipeTags
            .Where(x => x.RecipeId == recipeId)
            .Select(x => x.TagId)
            .ToListAsync();
        dbTagIds.Should().BeEquivalentTo([_mainTag.Id, _secondTag.Id]);

        EmailSendingService.SentEmails
            .Should().ContainSingle(e => e.Body.Contains(request.Title));
    }

    [Fact]
    public async Task ShouldNotCreateRecipe_WhenTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateRecipeDto(_mainRecipe.Title, "Another description", null, []);

        // Act
        var response = await Client.PostAsJsonAsync("recipes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        EmailSendingService.SentEmails.Should().BeEmpty();
    }
    
    [Fact]
    public async Task ShouldReturnMissingTagIds_WhenTagsDoNotExist()
    {
        // Arrange
        var missingTagId = Guid.NewGuid();
        var request = new CreateRecipeDto(
            "Pancakes",
            "Thin pancakes",
            null,
            [_mainTag.Id.Value, missingTagId]); 

        // Act
        var response = await Client.PostAsJsonAsync("recipes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadFromJsonAsync<MissingTagsResponse>(JsonOptions);
        body!.MissingTagIds.Should().BeEquivalentTo([missingTagId]);

        var exists = await Context.Recipes.AnyAsync(x => x.Title == request.Title);
        exists.Should().BeFalse();
    }

    [Theory]
    [InlineData("", 4)]          
    [InlineData("Pancakes", 0)]  
    public async Task ShouldReturnValidationProblem_WhenDataIsInvalid(string title, int servings)
    {
        // Arrange
        var request = new CreateRecipeDto(
            title,
            "Some description",
            new RecipeAttributesDto(30, servings, 100),
            []);

        // Act
        var response = await Client.PostAsJsonAsync("recipes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions);
        problem!.Errors.Should().NotBeEmpty();
    }
    
    public async Task InitializeAsync()
    {
        EmailSendingService.Clear();

        await Context.Tags.AddRangeAsync(_mainTag, _secondTag);
        await Context.Recipes.AddAsync(_mainRecipe);
        await Context.RecipeTags.AddAsync(RecipeTag.New(_mainRecipe.Id, _mainTag.Id));
        await SaveChangesAsync();
    }
    
    public async Task DisposeAsync()
    {
        Context.ChangeTracker.Clear();
        await Context.RecipeTags.ExecuteDeleteAsync();
        await Context.RecipeImages.ExecuteDeleteAsync();
        await Context.Recipes.ExecuteDeleteAsync();
        await Context.Tags.ExecuteDeleteAsync();
    }
}