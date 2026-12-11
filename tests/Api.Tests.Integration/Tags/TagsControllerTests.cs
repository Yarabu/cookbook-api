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

namespace Api.Tests.Integration.Tags;

public class TagsControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Tag _mainTag = TagsData.MainTag();

    [Fact]
    public async Task ShouldGetAllTags()
    {
        // Act
        var response = await Client.GetAsync("tags");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tags = await response.Content.ReadFromJsonAsync<List<TagDto>>(JsonOptions);
        tags.Should().ContainSingle(t => t.Id == _mainTag.Id.Value && t.Name == _mainTag.Name);
    }

    [Fact]
    public async Task ShouldGetTagById()
    {
        // Arrange
        var tagId = _mainTag.Id.Value;

        // Act
        var response = await Client.GetAsync($"tags/{tagId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tag = await response.Content.ReadFromJsonAsync<TagDto>(JsonOptions);
        tag!.Id.Should().Be(tagId);
        tag.Name.Should().Be(_mainTag.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenTagDoesNotExist()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"tags/{unknownId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateTag()
    {
        // Arrange
        var request = new CreateTagDto("Desserts");

        // Act
        var response = await Client.PostAsJsonAsync("tags", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdTag = await response.Content.ReadFromJsonAsync<TagDto>(JsonOptions);
        createdTag!.Name.Should().Be(request.Name);

        var tagId = new TagId(createdTag.Id);
        var dbTag = await Context.Tags.FirstAsync(x => x.Id == tagId);
        dbTag.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldNotCreateTag_WhenNameAlreadyExists()
    {
        // Arrange
        var request = new CreateTagDto(_mainTag.Name);

        // Act
        var response = await Client.PostAsJsonAsync("tags", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnValidationProblem_WhenNameIsEmpty()
    {
        // Arrange
        var request = new CreateTagDto("");

        // Act
        var response = await Client.PostAsJsonAsync("tags", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions);
        problem!.Status.Should().Be(400);
        problem.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task ShouldNotDeleteTag_WhenItIsLinkedToRecipe()
    {
        // Arrange
        var recipe = RecipesData.MainRecipe();
        await Context.Recipes.AddAsync(recipe);
        await Context.RecipeTags.AddAsync(RecipeTag.New(recipe.Id, _mainTag.Id));
        await SaveChangesAsync();

        // Act
        Context.Tags.Remove(_mainTag);
        var act = async () => await Context.SaveChangesAsync();

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
    }

    public async Task InitializeAsync()
    {
        await Context.Tags.AddAsync(_mainTag);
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