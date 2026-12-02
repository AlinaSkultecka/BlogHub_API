using BlogHub_API.Data.DTOs.User;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BlogHub_API.Tests.Integration;

public class UserEndpointTests
    : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly HttpClient _client;

    public UserEndpointTests(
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
    public async Task Register_DuplicateUsername_Returns409()
    {
        // Arrange
        var dto = new CreateUserDto
        {
            UserName = "TestUser",
            Email = "another@example.com",
            Password = "AnotherPassword123"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/User", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            409,
            body.GetProperty("status").GetInt32());

        Assert.Equal(
            "Conflict",
            body.GetProperty("title").GetString());

        Assert.Equal(
            "Username already exists.",
            body.GetProperty("detail").GetString());

        Assert.False(
            string.IsNullOrWhiteSpace(
                body.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task Login_ValidCredentials_Returns200AndToken()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "TestPassword123"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/User/login", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        var token = body.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Login_InvalidCredentials_Returns401()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "WrongPassword"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/User/login", request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_OwnAccount_Returns204()
    {
        // Arrange
        await AuthenticateAsync();

        var dto = new UpdateUserDto
        {
            UserID = 1,
            Email = "updated@example.com"
        };

        // Act
        var response = await _client.PutAsJsonAsync(
            "/api/User", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_AnotherAccount_Returns403()
    {
        // Arrange
        await AuthenticateAsync();

        var dto = new UpdateUserDto
        {
            UserID = 2,
            Email = "updated@example.com"
        };

        // Act
        var response = await _client.PutAsJsonAsync(
            "/api/User", dto);

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task DeleteUser_AnotherAccount_Returns403()
    {
        // Arrange
        await AuthenticateAsync();

        // Act
        var response = await _client.DeleteAsync(
            "/api/User/2");

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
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