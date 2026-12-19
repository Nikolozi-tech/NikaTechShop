using System.Security.Claims;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Auth
{
    // Everything about tokens lives here, so AuthService only deals with users.
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateAccessToken(User user);

        // Only Hash is stored in the database; Token is sent to the client once.
        (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken();

        bool IsRefreshTokenValid(string refreshToken, string storedHash);

        // Reads the user from an access token that may already be expired.
        ClaimsPrincipal? GetPrincipalFromToken(string token);
    }
}
