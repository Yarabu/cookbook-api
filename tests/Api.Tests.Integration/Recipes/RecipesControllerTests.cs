using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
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
    private readonly Recipe _secondRecipe = RecipesData.SecondRecipe();

    private record MissingTagsResponse(string Message, List<Guid> MissingTagIds);

    [Fact]
    public async Task ShouldGetAllRecipesWithTags()
    {
        // Act
        var response = await Client.GetAsync("recipes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var recipes = await response.Content.ReadFromJsonAsync<List<RecipeDto>>(JsonOptions);
        recipes.Should().HaveCount(2);
        var recipe = recipes!.Single(r => r.Id == _mainRecipe.Id.Value);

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
    
    [Fact]
    public async Task ShouldUpdateRecipeDetails()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            "Green borscht",
            "With sorrel",
            new RecipeAttributesDto(60, 4, 180),
            [_mainTag.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{_mainRecipe.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbRecipe = await Context.Recipes.AsNoTracking().FirstAsync(x => x.Id == _mainRecipe.Id);
        dbRecipe.Title.Should().Be(request.Title);
        dbRecipe.Description.Should().Be(request.Description);
        dbRecipe.Attributes.CookingTimeMinutes.Should().Be(60);
        dbRecipe.Attributes.Calories.Should().Be(180);
        dbRecipe.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldSyncTags_WhenUpdatingRecipe()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            _mainRecipe.Title,
            _mainRecipe.Description,
            null,
            [_secondTag.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{_mainRecipe.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbTagIds = await Context.RecipeTags
            .Where(x => x.RecipeId == _mainRecipe.Id)
            .Select(x => x.TagId)
            .ToListAsync();
        dbTagIds.Should().BeEquivalentTo([_secondTag.Id]);

        var updated = await response.Content.ReadFromJsonAsync<RecipeDto>(JsonOptions);
        updated!.Tags.Should().ContainSingle(t => t.Id == _secondTag.Id.Value);
    }

    [Fact]
    public async Task ShouldRemoveAllTagLinks_ButKeepTags_WhenTagListIsEmpty()
    {
        // Arrange
        var request = new UpdateRecipeDto(_mainRecipe.Title, _mainRecipe.Description, null, []);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{_mainRecipe.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var linksCount = await Context.RecipeTags.CountAsync(x => x.RecipeId == _mainRecipe.Id);
        linksCount.Should().Be(0);

        var tagExists = await Context.Tags.AnyAsync(x => x.Id == _mainTag.Id);
        tagExists.Should().BeTrue();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdatingUnknownRecipe()
    {
        // Arrange
        var request = new UpdateRecipeDto("Any title", "Any description", null, []);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenTitleBelongsToAnotherRecipe()
    {
        // Arrange
        var request = new UpdateRecipeDto(_secondRecipe.Title, "Description", null, []);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{_mainRecipe.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotChangeAnything_WhenTagsDoNotExist()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            "New title",
            "New description",
            null,
            [Guid.NewGuid()]);

        // Act
        var response = await Client.PutAsJsonAsync($"recipes/{_mainRecipe.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbRecipe = await Context.Recipes.AsNoTracking().FirstAsync(x => x.Id == _mainRecipe.Id);
        dbRecipe.Title.Should().Be(_mainRecipe.Title);

        var dbTagIds = await Context.RecipeTags
            .Where(x => x.RecipeId == _mainRecipe.Id)
            .Select(x => x.TagId)
            .ToListAsync();
        dbTagIds.Should().BeEquivalentTo([_mainTag.Id]);
    }

    [Fact]
    public async Task ShouldDeleteRecipe_WithCascadeToLinksAndImages()
    {
        // Arrange
        await Context.RecipeImages.AddAsync(
            RecipeImage.New(RecipeImageId.New(), "photo.jpg", _mainRecipe.Id));
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"recipes/{_mainRecipe.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        (await Context.Recipes.AnyAsync(x => x.Id == _mainRecipe.Id)).Should().BeFalse();
        (await Context.RecipeTags.AnyAsync(x => x.RecipeId == _mainRecipe.Id)).Should().BeFalse();
        (await Context.RecipeImages.AnyAsync(x => x.RecipeId == _mainRecipe.Id)).Should().BeFalse();
        (await Context.Tags.AnyAsync(x => x.Id == _mainTag.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeletingUnknownRecipe()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"recipes/{unknownId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenRecipeIdIsNotGuid()
    {
        // Arrange
        var invalidId = "abc";

        // Act
        var response = await Client.DeleteAsync($"recipes/{invalidId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    [Fact]
    public async Task ShouldUploadRecipeImage()
    {
        // Arrange
        using var form = CreateFileContent("borscht.jpg", "image/jpeg");

        // Act
        var response = await Client.PostAsync($"recipes/{_mainRecipe.Id.Value}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var image = await response.Content.ReadFromJsonAsync<RecipeImageDto>(JsonOptions);
        image!.OriginalName.Should().Be("borscht.jpg");
        image.RecipeId.Should().Be(_mainRecipe.Id.Value);

        var imageId = new RecipeImageId(image.Id);
        var dbImage = await Context.RecipeImages.AsNoTracking().FirstAsync(x => x.Id == imageId);
        dbImage.RecipeId.Should().Be(_mainRecipe.Id);

        File.Exists(Path.Combine("uploads", image.FilePath)).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUploadingImageForUnknownRecipe()
    {
        // Arrange
        using var form = CreateFileContent("borscht.jpg", "image/jpeg");

        // Act
        var response = await Client.PostAsync($"recipes/{Guid.NewGuid()}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenFileIsNotImage()
    {
        // Arrange
        using var form = CreateFileContent("notes.txt", "text/plain");

        // Act
        var response = await Client.PostAsync($"recipes/{_mainRecipe.Id.Value}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await Context.RecipeImages.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenFileIsMissing()
    {
        // Arrange
        using var form = new MultipartFormDataContent();

        // Act
        var response = await Client.PostAsync($"recipes/{_mainRecipe.Id.Value}/images", form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    private static MultipartFormDataContent CreateFileContent(string fileName, string contentType)
    {
        var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        var form = new MultipartFormDataContent();
        form.Add(fileContent, "file", fileName);
        return form;
    }
    
    public async Task InitializeAsync()
    {
        EmailSendingService.Clear();

        await Context.Tags.AddRangeAsync(_mainTag, _secondTag);
        await Context.Recipes.AddRangeAsync(_mainRecipe, _secondRecipe);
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