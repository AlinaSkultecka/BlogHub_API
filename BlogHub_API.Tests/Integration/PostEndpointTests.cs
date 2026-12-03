using BlogHub_API.Data.DTOs.Post;
using BlogHub_API.Data.DTOs.User;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BlogHub_API.Tests.Integration;

public class PostEndpointTests
    : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly HttpClient _client;

    public PostEndpointTests(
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
    public async Task CreatePost_ValidToken_Returns201()
    {
        // Arrange
        await AuthenticateAsync();

        var dto = new CreatePostDto
        {
            Title = "Learning C#",
            Text = "Introduction to C#",
            CategoryID = 4
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Post", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var post = await response.Content
            .ReadFromJsonAsync<PostDto>();

        Assert.NotNull(post);
        Assert.Equal(10, post.PostID);
        Assert.Equal("Learning C#", post.Title);
        Assert.Equal("Introduction to C#", post.Text);
        Assert.Equal(4, post.CategoryID);
        Assert.Equal(1, post.UserID);
    }

    [Fact]
    public async Task CreatePost_NoToken_Returns401()
    {
        // Arrange
        var dto = new CreatePostDto
        {
            Title = "Learning C#",
            Text = "Introduction to C#",
            CategoryID = 4
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Post", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreatePost_EmptyTitle_Returns400()
    {
        // Arrange
        await AuthenticateAsync();

        var dto = new CreatePostDto
        {
            Title = "",
            Text = "Introduction to C#",
            CategoryID = 4
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Post", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task SearchByTitle_ValidSearch_Returns200()
    {
        // Arrange
        await AuthenticateAsync();

        var title = Uri.EscapeDataString("C#");

        // Act
        var response = await _client.GetAsync(
            $"/api/Post/search/title?title={title}");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var posts = await response.Content
            .ReadFromJsonAsync<List<PostDto>>();

        Assert.NotNull(posts);

        var post = Assert.Single(posts);

        Assert.Equal(10, post.PostID);
        Assert.Equal("Learning C#", post.Title);
        Assert.Equal(4, post.CategoryID);
    }

    [Fact]
    public async Task CreatePost_InvalidToken_Returns401()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", "invalid-token");

        var dto = new CreatePostDto
        {
            Title = "Learning C#",
            Text = "Introduction to C#",
            CategoryID = 4
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Post", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    private async Task AuthenticateAsync()
    {
        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "TestPassword123"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/User/login", request);

        response.EnsureSuccessStatusCode();

        var body = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        var token = body.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}