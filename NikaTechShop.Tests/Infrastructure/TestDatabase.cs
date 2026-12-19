using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NikaTechShop.Data;
using NikaTechShop.Models;

namespace NikaTechShop.Tests.Infrastructure;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<NikaTechShopDbContext> _options;

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<NikaTechShopDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public NikaTechShopDbContext CreateContext()
    {
        return new NikaTechShopDbContext(_options);
    }

    public NikaTechShopDbContext CreateContext(params IInterceptor[] interceptors)
    {
        var options = new DbContextOptionsBuilder<NikaTechShopDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(interceptors)
            .Options;

        return new NikaTechShopDbContext(options);
    }

    public async Task<User> AddUserAsync(
        string email = "customer@test.local",
        string role = Roles.Customer)
    {
        await using var context = CreateContext();

        var user = new User
        {
            FullName = "Test User",
            Email = email,
            PasswordHash = "hash",
            Role = role
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    public async Task<Category> AddCategoryAsync(string name = "Laptops")
    {
        await using var context = CreateContext();

        var category = new Category { Name = name };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return category;
    }

    public async Task<Product> AddProductAsync(
        int categoryId,
        string name = "Laptop",
        decimal price = 100m,
        int stock = 10)
    {
        await using var context = CreateContext();

        var product = new Product
        {
            Name = name,
            Description = "Test product",
            Price = price,
            StockQuantity = stock,
            CategoryId = categoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return product;
    }

    public async Task AddEmptyCartAsync(int userId)
    {
        await using var context = CreateContext();

        context.Carts.Add(new Cart { UserId = userId });
        await context.SaveChangesAsync();
    }

    public async Task AddCartItemAsync(int userId, int productId, int quantity)
    {
        await using var context = CreateContext();

        var cart = await context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();
        }

        context.CartItems.Add(new CartItem
        {
            CartId = cart.Id,
            ProductId = productId,
            Quantity = quantity
        });

        await context.SaveChangesAsync();
    }

    public async Task SetProductStockAsync(int productId, int stock)
    {
        await using var context = CreateContext();

        var product = await context.Products.SingleAsync(p => p.Id == productId);
        product.StockQuantity = stock;

        await context.SaveChangesAsync();
    }

    public async Task SetProductPriceAsync(int productId, decimal price)
    {
        await using var context = CreateContext();

        var product = await context.Products.SingleAsync(p => p.Id == productId);
        product.Price = price;

        await context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
