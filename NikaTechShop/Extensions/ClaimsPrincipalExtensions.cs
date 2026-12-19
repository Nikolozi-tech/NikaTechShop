using System.Security.Claims;
using NikaTechShop.Exceptions;

namespace NikaTechShop.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Reads the id of the logged-in user from the access token.
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(value, out var userId))
            {
                throw new UnauthorizedException(
                    "The access token does not contain a valid user id.");
            }

            return userId;
        }
    }
}
