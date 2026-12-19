using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NikaTechShop.Models;
using NikaTechShop.Settings;

namespace NikaTechShop.Services.Auth
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _settings = options.Value;
        }

        // Used here and in Program.cs, so tokens are checked the same way everywhere.
        public static TokenValidationParameters CreateValidationParameters(
            JwtSettings settings,
            bool validateLifetime = true)
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,

                ValidateAudience = true,
                ValidAudience = settings.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(settings.Key)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

                ValidateLifetime = validateLifetime,
                ClockSkew = TimeSpan.Zero
            };
        }

        public (string Token, DateTime ExpiresAt) CreateAccessToken(User user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        public (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken()
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            return (token, Hash(token), DateTime.UtcNow.AddDays(_settings.RefreshTokenDays));
        }

        public bool IsRefreshTokenValid(string refreshToken, string storedHash)
        {
            // Constant-time comparison, so response time does not leak how many bytes matched.
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(storedHash),
                Convert.FromBase64String(Hash(refreshToken)));
        }

        public ClaimsPrincipal? GetPrincipalFromToken(string token)
        {
            try
            {
                // The signature is still checked; only the lifetime is ignored,
                // so the client can refresh both before and after expiry.
                return new JwtSecurityTokenHandler().ValidateToken(
                    token,
                    CreateValidationParameters(_settings, validateLifetime: false),
                    out _);
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private static string Hash(string token)
        {
            return Convert.ToBase64String(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }
    }
}
