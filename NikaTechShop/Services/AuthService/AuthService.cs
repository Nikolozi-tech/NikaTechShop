using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NikaTechShop.Data;
using NikaTechShop.DTO.Auth;
using NikaTechShop.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NikaTechShop.Services.AuthService
{
    public class AuthService : IAuthService
    {
        
        private readonly NikaTechShopDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordhasher = new();         
        public AuthService(NikaTechShopDbContext context, IConfiguration configuration  )
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var existingUser = await _context.Users.AnyAsync(u => u.Email == email);

            if (existingUser)
                return null;

            var user = new User
            {
                Email = email,
                FullName = request.FullName.Trim(),
                Role = "Customer"
            };

            user.PasswordHash = _passwordhasher.HashPassword(user, request.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return GenerateToken(user);


        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return null;
            }

            var result = _passwordhasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            return GenerateToken(user);
        }

        private AuthResponse GenerateToken(User user)
        {
            var key = _configuration["Jwt:Key"]!;
            var issuer = _configuration["Jwt:Issuer"]!;
            var audience = _configuration["Jwt:Audience"]!;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var securityKey = new SymmetricSecurityKey(
          Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );
            return new AuthResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };


        }
    }
}
