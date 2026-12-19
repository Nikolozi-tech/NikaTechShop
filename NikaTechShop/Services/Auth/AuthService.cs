using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Auth;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly NikaTechShopDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            NikaTechShopDbContext context,
            IPasswordHasher<User> passwordHasher,
            ITokenService tokenService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var email = NormalizeEmail(request.Email);

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                throw new ConflictException("Email already exists.");
            }

            var user = new User
            {
                Email = email,
                FullName = request.FullName.Trim(),
                Role = Roles.Customer
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var email = NormalizeEmail(request.Email);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            // The same message for a wrong email and a wrong password,
            // so nobody can find out which emails are registered.
            if (user == null)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            }

            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var principal = _tokenService.GetPrincipalFromToken(request.Token);
            var userIdValue = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
            {
                throw new UnauthorizedException("Invalid or expired refresh token.");
            }

            var user = await _context.Users.FindAsync(userId);

            if (user?.RefreshToken == null ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow ||
                !_tokenService.IsRefreshTokenValid(request.RefreshToken, user.RefreshToken))
            {
                throw new UnauthorizedException("Invalid or expired refresh token.");
            }

            return await IssueTokensAsync(user);
        }

        private async Task<AuthResponse> IssueTokensAsync(User user)
        {
            var accessToken = _tokenService.CreateAccessToken(user);
            var refreshToken = _tokenService.CreateRefreshToken();

            // A new refresh token replaces the old one, so a used token cannot be used again.
            user.RefreshToken = refreshToken.Hash;
            user.RefreshTokenExpiryTime = refreshToken.ExpiresAt;

            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Token = accessToken.Token,
                RefreshToken = refreshToken.Token,
                ExpiresAt = accessToken.ExpiresAt,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
