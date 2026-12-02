using BlogHub_API.Extensions;
using System.Security.Claims;
using Xunit;

namespace BlogHub_API.Tests.Extensions;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_ValidClaim_ReturnsUserId()
    {
        // Arrange
        var user = CreateUser("5");

        // Act
        var result = user.GetUserId();

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void GetUserId_MissingClaim_ReturnsNull()
    {
        // Arrange
        var user = new ClaimsPrincipal(
            new ClaimsIdentity());

        // Act
        var result = user.GetUserId();

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("0")]
    [InlineData("-5")]
    public void GetUserId_InvalidClaim_ReturnsNull(
        string claimValue)
    {
        // Arrange
        var user = CreateUser(claimValue);

        // Act
        var result = user.GetUserId();

        // Assert
        Assert.Null(result);
    }

    private static ClaimsPrincipal CreateUser(string userId)
    {
        var claims = new[]
        {
            new Claim("UserID", userId)
        };

        var identity = new ClaimsIdentity(claims, "Test");

        return new ClaimsPrincipal(identity);
    }
}