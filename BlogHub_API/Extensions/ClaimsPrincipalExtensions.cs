using System.Security.Claims;

namespace BlogHub_API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst("UserID");

        if (int.TryParse(claim?.Value, out var userId) && userId > 0)
        {
            return userId;
        }

        return null;
    }
}