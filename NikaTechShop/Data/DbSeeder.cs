using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Models;

namespace NikaTechShop.Data
{
    public static class DbSeeder
    {
        // Creates the first Admin from the "SeedAdmin" config section,
        // because /api/auth/register always creates Customers.
        public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration configuration)
        {
            var email = configuration["SeedAdmin:Email"]?.Trim().ToLowerInvariant();
            var password = configuration["SeedAdmin:Password"];
            var fullName = configuration["SeedAdmin:FullName"] ?? "Administrator";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<NikaTechShopDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

            if (await context.Users.AnyAsync(u => u.Email == email))
                return;

            var admin = new User
            {
                FullName = fullName,
                Email = email,
                Role = Roles.Admin
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, password);

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}
