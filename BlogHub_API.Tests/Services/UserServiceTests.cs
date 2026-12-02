using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.User;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Moq;
using Xunit;

namespace BlogHub_API.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepo> _repoMock;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _repoMock = new Mock<IUserRepo>();

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "TestOnlySecretKeyForUnitTesting123456789",
            ["Jwt:Issuer"] = "BlogHubAPI",
            ["Jwt:Audience"] = "BlogHubClient",
            ["Jwt:ExpiresInMinutes"] = "20"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _service = new UserService(
            _repoMock.Object,
            configuration);
    }

    [Fact]
    public async Task GetAllAsync_ExistingUsers_ReturnsDtos()
    {
        // Arrange
        var users = new List<User>
        {
            new User
            {
                UserID = 1,
                UserName = "TestUser",
                Email = "test@example.com"
            }
        };

        _repoMock
            .Setup(repo => repo.GetAllUsersAsync())
            .ReturnsAsync(users);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        var user = Assert.Single(result);

        Assert.Equal(1, user.UserID);
        Assert.Equal("TestUser", user.UserName);
        Assert.Equal("test@example.com", user.Email);
    }

    [Fact]
    public async Task GetAllAsync_NoUsers_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.GetAllUsersAsync())
            .ReturnsAsync(new List<User>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_ValidDto_AddsUser()
    {
        // Arrange
        var dto = new CreateUserDto
        {
            UserName = "TestUser",
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        // Act
        await _service.AddAsync(dto);

        // Assert
        _repoMock.Verify(
            repo => repo.AddUserAsync(
                It.Is<User>(u =>
                    u.UserName == "TestUser" &&
                    u.Email == "test@example.com")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingUser_UpdatesEmail()
    {
        // Arrange
        var user = new User
        {
            UserID = 1,
            UserName = "TestUser",
            Email = "old@example.com",
            Password = "ExistingPassword123"
        };

        var dto = new UpdateUserDto
        {
            UserID = 1,
            Email = "new@example.com"
        };

        _repoMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UpdateAsync(dto);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(
                It.Is<User>(u =>
                    u.UserID == 1 &&
                    u.Email == "new@example.com")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NoNewPassword_PreservesPassword()
    {
        // Arrange
        var user = new User
        {
            UserID = 1,
            UserName = "TestUser",
            Email = "old@example.com",
            Password = "ExistingPassword123"
        };

        var dto = new UpdateUserDto
        {
            UserID = 1,
            Email = "new@example.com",
            Password = null
        };

        _repoMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UpdateAsync(dto);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(
                It.Is<User>(u =>
                    u.Password == "ExistingPassword123")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_UserDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var dto = new UpdateUserDto
        {
            UserID = 999,
            Email = "new@example.com"
        };

        _repoMock
            .Setup(repo => repo.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _service.UpdateAsync(dto);

        // Assert
        Assert.False(result);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingUser_ReturnsTrue()
    {
        // Arrange
        var user = new User
        {
            UserID = 1,
            UserName = "TestUser"
        };

        _repoMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.DeleteUserAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_UserDoesNotExist_ReturnsFalse()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result);

        _repoMock.Verify(
            repo => repo.DeleteUserAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwt()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "TestPassword123"
        };

        _repoMock
            .Setup(repo => repo.LoginAsync(
                request.UserName,
                request.Password))
            .ReturnsAsync(1);

        // Act
        var token = await _service.LoginAsync(request);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(token));

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token!);

        Assert.Equal("BlogHubAPI", jwt.Issuer);
        Assert.Contains("BlogHubClient", jwt.Audiences);

        Assert.Contains(
            jwt.Claims,
            claim => claim.Type == "UserID" &&
                     claim.Value == "1");

        Assert.True(jwt.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public async Task LoginAsync_InvalidCredentials_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "WrongPassword"
        };

        _repoMock
            .Setup(repo => repo.LoginAsync(
                request.UserName,
                request.Password))
            .ReturnsAsync(-1);

        // Act
        var token = await _service.LoginAsync(request);

        // Assert
        Assert.Null(token);
    }
}