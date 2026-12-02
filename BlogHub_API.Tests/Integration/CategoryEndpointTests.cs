using BlogHub_API.Data.DTOs.Category;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace BlogHub_API.Tests.Integration;

public class CategoryEndpointTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CategoryEndpointTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task GetCategories_Returns200AndCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/Category");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var categories = await response.Content
            .ReadFromJsonAsync<List<CategoryResponseDto>>();

        Assert.NotNull(categories);

        var category = Assert.Single(categories);

        Assert.Equal(4, category.CategoryID);
        Assert.Equal("Technology", category.CategoryName);
    }
}