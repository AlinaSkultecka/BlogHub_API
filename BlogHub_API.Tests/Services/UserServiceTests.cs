using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.User;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Moq;
using Xunit;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepo> _repoMock;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _repoMock = new Mock<IUserRepo>();
        _passwordHasher = new PasswordHasher<User>();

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
            configuration,
            _passwordHasher);
    }

    [Fact]
    public async Task GetAllAsync_ExistingUsers_ReturnsDtos()
    {
        // Arrange
        var users = new List<User>
        {
            CreateTestUser()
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
    public async Task AddAsync_DuplicateUsername_ThrowsConflictException()
    {
        // Arrange
        var existingUser = CreateTestUser();

        var dto = new CreateUserDto
        {
            UserName = "TestUser",
            Email = "another@example.com",
            Password = "AnotherPassword123"
        };

        _repoMock
            .Setup(repo => repo.GetByUserNameAsync(dto.UserName))
            .ReturnsAsync(existingUser);

        // Act
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _service.AddAsync(dto));

        // Assert
        Assert.Equal(
            "Username already exists.",
            exception.Message);

        _repoMock.Verify(
            repo => repo.GetByUserNameAsync(dto.UserName),
            Times.Once);

        // Ensure the duplicate user is never saved.
        _repoMock.Verify(
            repo => repo.AddUserAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task AddAsync_Password_IsNotStoredAsPlaintext()
    {
        // Arrange
        var dto = new CreateUserDto
        {
            UserName = "TestUser",
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        User? savedUser = null;

        _repoMock
            .Setup(repo => repo.AddUserAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        // Act
        await _service.AddAsync(dto);

        // Assert
        Assert.NotNull(savedUser);
        Assert.False(
            string.IsNullOrWhiteSpace(savedUser.PasswordHash));

        Assert.NotEqual(
            dto.Password,
            savedUser.PasswordHash);
    }

    [Fact]
    public async Task AddAsync_GeneratedHash_VerifiesCorrectPassword()
    {
        // Arrange
        var dto = new CreateUserDto
        {
            UserName = "TestUser",
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        User? savedUser = null;

        _repoMock
            .Setup(repo => repo.AddUserAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        // Act
        await _service.AddAsync(dto);

        // Assert
        Assert.NotNull(savedUser);

        var result = _passwordHasher.VerifyHashedPassword(
            savedUser,
            savedUser.PasswordHash,
            dto.Password);

        Assert.Equal(
            PasswordVerificationResult.Success,
            result);
    }

    [Fact]
    public async Task AddAsync_SamePasswords_GenerateDifferentHashes()
    {
        // Arrange
        var firstDto = new CreateUserDto
        {
            UserName = "FirstUser",
            Email = "first@example.com",
            Password = "SamePassword123"
        };

        var secondDto = new CreateUserDto
        {
            UserName = "SecondUser",
            Email = "second@example.com",
            Password = "SamePassword123"
        };

        var savedUsers = new List<User>();

        _repoMock
            .Setup(repo => repo.AddUserAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUsers.Add(user))
            .Returns(Task.CompletedTask);

        // Act
        await _service.AddAsync(firstDto);
        await _service.AddAsync(secondDto);

        // Assert
        Assert.Equal(2, savedUsers.Count);

        Assert.NotEqual(
            savedUsers[0].PasswordHash,
            savedUsers[1].PasswordHash);
    }

    [Fact]
    public async Task UpdateAsync_ExistingUser_UpdatesEmail()
    {
        // Arrange
        var user = CreateTestUser();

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
    public async Task UpdateAsync_NoNewPassword_PreservesHash()
    {
        // Arrange
        var user = CreateTestUser();
        var originalHash = user.PasswordHash;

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
        Assert.Equal(originalHash, user.PasswordHash);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(user),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NewPassword_GeneratesNewHash()
    {
        // Arrange
        var user = CreateTestUser();
        var originalHash = user.PasswordHash;

        var dto = new UpdateUserDto
        {
            UserID = 1,
            Email = "new@example.com",
            Password = "NewPassword123"
        };

        _repoMock
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UpdateAsync(dto);

        // Assert
        Assert.True(result);

        Assert.NotEqual(originalHash, user.PasswordHash);
        Assert.NotEqual(dto.Password, user.PasswordHash);

        var newPasswordResult =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

        var oldPasswordResult =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                "TestPassword123");

        Assert.Equal(
            PasswordVerificationResult.Success,
            newPasswordResult);

        Assert.Equal(
            PasswordVerificationResult.Failed,
            oldPasswordResult);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(user),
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
        var user = CreateTestUser();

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
        var user = CreateTestUser();

        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "TestPassword123"
        };

        _repoMock
            .Setup(repo => repo.GetByUserNameAsync("TestUser"))
            .ReturnsAsync(user);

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
    public async Task LoginAsync_WrongPassword_ReturnsNull()
    {
        // Arrange
        var user = CreateTestUser();

        var request = new LoginRequestDto
        {
            UserName = "TestUser",
            Password = "WrongPassword"
        };

        _repoMock
            .Setup(repo => repo.GetByUserNameAsync("TestUser"))
            .ReturnsAsync(user);

        // Act
        var token = await _service.LoginAsync(request);

        // Assert
        Assert.Null(token);

        _repoMock.Verify(
            repo => repo.UpdateUserAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_UnknownUser_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            UserName = "UnknownUser",
            Password = "TestPassword123"
        };

        _repoMock
            .Setup(repo => repo.GetByUserNameAsync("UnknownUser"))
            .ReturnsAsync((User?)null);

        // Act
        var token = await _service.LoginAsync(request);

        // Assert
        Assert.Null(token);
    }

    private User CreateTestUser()
    {
        var user = new User
        {
            UserID = 1,
            UserName = "TestUser",
            Email = "test@example.com"
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            "TestPassword123");

        return user;
    }
}