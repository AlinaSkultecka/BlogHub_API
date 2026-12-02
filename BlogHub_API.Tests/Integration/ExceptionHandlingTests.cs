using BlogHub_API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BlogHub_API.Tests.Integration;

public class ExceptionHandlingTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ExceptionHandlingTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreatePost_InvalidCategory_Returns400()
    {
        using var client = _factory.CreateClient();

        await AuthenticateAsync(client);

        var response = await client.PostAsJsonAsync(
            "/api/Post",
            new
            {
                title = "Test post",
                text = "Test content",
                categoryID = 999
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            "Category does not exist.",
            problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task CreateComment_NonexistentPost_Returns400()
    {
        using var client = _factory.CreateClient();

        await AuthenticateAsync(client);

        var response = await client.PostAsJsonAsync(
            "/api/Comment",
            new
            {
                postID = 999,
                text = "Test comment"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            "Post not found.",
            problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task CreateComment_OwnPost_Returns403()
    {
        // Simulate a post owned by the authenticated user.
        var postRepoMock = new Mock<IPostRepo>();

        postRepoMock
            .Setup(repo => repo.GetByIdAsync(10))
            .ReturnsAsync(new BlogHub_API.Data.Entities.Post
            {
                PostID = 10,
                UserID = 1
            });

        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPostRepo>();

                services.AddSingleton<IPostRepo>(
                    postRepoMock.Object);
            });
        });

        using var client = factory.CreateClient();

        await AuthenticateAsync(client);

        var response = await client.PostAsJsonAsync(
            "/api/Comment",
            new
            {
                postID = 10,
                text = "My own post"
            });

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            "You cannot comment on your own post.",
            problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task GetCategories_RepositoryFailure_Returns500()
    {
        using var factory = CreateFailingFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/Category");

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            500,
            problem.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task GetCategories_RepositoryFailure_HidesInternalDetails()
    {
        using var factory = CreateFailingFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/Category");

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        var content = await response.Content
            .ReadAsStringAsync();

        Assert.DoesNotContain(
            "Internal database connection failure",
            content);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            "An unexpected error occurred.",
            problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task GetCategories_RepositoryFailure_ReturnsProblemDetails()
    {
        using var factory = CreateFailingFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/Category");

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var problem = await ReadProblemAsync(response);

        Assert.Equal(
            "Internal Server Error",
            problem.GetProperty("title").GetString());

        Assert.Equal(
            500,
            problem.GetProperty("status").GetInt32());

        Assert.Equal(
            "/api/Category",
            problem.GetProperty("instance").GetString());

        Assert.False(
            string.IsNullOrWhiteSpace(
                problem.GetProperty("traceId").GetString()));
    }

    private WebApplicationFactory<Program> CreateFailingFactory()
    {
        var categoryRepoMock = new Mock<ICategoryRepo>();

        // Simulate an unexpected infrastructure failure.
        categoryRepoMock
            .Setup(repo => repo.GetAllCategoriesAsync())
            .ThrowsAsync(new InvalidOperationException(
                "Internal database connection failure"));

        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ICategoryRepo>();

                services.AddSingleton<ICategoryRepo>(
                    categoryRepoMock.Object);
            });
        });
    }

    private static async Task AuthenticateAsync(
        HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/User/login",
            new
            {
                userName = "TestUser",
                password = "TestPassword123"
            });

        response.EnsureSuccessStatusCode();

        var result = await ReadProblemAsync(response);

        var token = result.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    private static async Task<JsonElement> ReadProblemAsync(
        HttpResponseMessage response)
    {
        var content = await response.Content
            .ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        return document.RootElement.Clone();
    }
}