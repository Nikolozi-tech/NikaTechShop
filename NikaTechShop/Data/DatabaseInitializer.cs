using Microsoft.EntityFrameworkCore;

namespace NikaTechShop.Data
{
    public static class DatabaseInitializer
    {
        // Runs once at startup, before the app starts taking requests.
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            // In a container nobody runs "dotnet ef database update" by hand,
            // so the app applies pending migrations itself when this setting is on.
            // If it fails, the app stops: better than running against a broken database.
            if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<NikaTechShopDbContext>();

                app.Logger.LogInformation("Applying database migrations...");
                await context.Database.MigrateAsync();
            }

            // Creates the first admin only when the "SeedAdmin" section is configured.
            try
            {
                await DbSeeder.SeedAdminAsync(app.Services, app.Configuration);
            }
            catch (Exception ex)
            {
                app.Logger.LogError(ex, "Admin seeding failed. Database may not be migrated.");
            }
        }
    }
}
