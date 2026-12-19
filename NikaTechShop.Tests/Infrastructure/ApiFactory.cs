using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NikaTechShop.Data;
using NikaTechShop.DTO.Auth;
using NikaTechShop.DTO.Common;
using NikaTechShop.Models;

namespace NikaTechShop.Tests.Infrastructure;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@tests.local";
    public const string CustomerEmail = "customer@tests.local";
    public const string Password = "Passw0rd!123";

    private readonly SqliteConnection _connection;

    static ApiFactory()
    {
        Environment.SetEnvironmentVariable(
            "Jwt__Key",
            "integration-tests-signing-key-that-is-long-enough-for-hmac-sha256");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "NikaTechShop");
        Environment.SetEnvironmentVariable("Jwt__Audience", "NikaTechShopClient");
    }

    public ApiFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<NikaTechShopDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new NikaTechShopDbContext(options);
        context.Database.EnsureCreated();

        var hasher = new PasswordHasher<User>();

        var admin = new User
        {
            FullName = "Test Admin",
            Email = AdminEmail,
            Role = Roles.Admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, Password);

        var customer = new User
        {
            FullName = "Test Customer",
            Email = CustomerEmail,
            Role = Roles.Customer
        };
        customer.PasswordHash = hasher.HashPassword(customer, Password);

        var product = new Product
        {
            Name = "Test Laptop",
            Description = "Seeded for integration tests",
            Price = 1200m,
            StockQuantity = 5,
            Category = new Category { Name = "Laptops" }
        };

        context.Users.AddRange(admin, customer);
        context.Products.Add(product);
        context.SaveChanges();

        ProductId = product.Id;
    }

    public int ProductId { get; }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(string email)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { Email = email, Password });

        response.EnsureSuccessStatusCode();

        // Every endpoint wraps its result in ApiResponse, so the token is inside Data.
        var auth = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.Data!.Token);

        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var registrations = services
                .Where(d => IsDbContextRegistration(d.ServiceType))
                .ToList();

            foreach (var registration in registrations)
            {
                services.Remove(registration);
            }

            services.AddDbContext<NikaTechShopDbContext>(
                options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }

    private static bool IsDbContextRegistration(Type serviceType)
    {
        if (serviceType == typeof(DbContextOptions<NikaTechShopDbContext>))
        {
            return true;
        }

        return serviceType.IsGenericType
            && serviceType.GenericTypeArguments.Contains(typeof(NikaTechShopDbContext))
            && serviceType.Name.StartsWith(
                "IDbContextOptionsConfiguration",
                StringComparison.Ordinal);
    }
}
