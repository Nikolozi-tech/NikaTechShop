using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NikaTechShop.Exceptions;
using NikaTechShop.Services.Orders;
using NikaTechShop.Services.Products;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Unit;

public class OrderServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose()
    {
        _db.Dispose();
    }

    private OrderService CreateService()
    {
        return new OrderService(_db.CreateContext(), NullLogger<OrderService>.Instance);
    }

    [Fact]
    public async Task CreateOrder_UserHasNoCart_ThrowsBadRequest()
    {
        var user = await _db.AddUserAsync();

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().CreateOrderAsync(user.Id));

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.Orders.ToListAsync());
    }

    [Fact]
    public async Task CreateOrder_EmptyCart_ThrowsBadRequest()
    {
        var user = await _db.AddUserAsync();
        await _db.AddEmptyCartAsync(user.Id);

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().CreateOrderAsync(user.Id));

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.Orders.ToListAsync());
    }

    [Fact]
    public async Task CreateOrder_CalculatesTotalAmountCorrectly()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var keyboard = await _db.AddProductAsync(category.Id, "Keyboard", 10.50m, 20);
        var monitor = await _db.AddProductAsync(category.Id, "Monitor", 99.99m, 20);

        await _db.AddCartItemAsync(user.Id, keyboard.Id, 2);
        await _db.AddCartItemAsync(user.Id, monitor.Id, 3);

        var order = await CreateService().CreateOrderAsync(user.Id);

        Assert.Equal(320.97m, order.TotalAmount);
        Assert.Equal(2, order.Items.Count);

        await using var verification = _db.CreateContext();
        var stored = await verification.Orders.SingleAsync();

        Assert.Equal(320.97m, stored.TotalAmount);
        Assert.Equal(user.Id, stored.UserId);
    }

    [Fact]
    public async Task CreateOrder_StoresProductPriceAtTimeOfOrder()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, "Laptop", 100m, 10);

        await _db.AddCartItemAsync(user.Id, product.Id, 2);

        var order = await CreateService().CreateOrderAsync(user.Id);

        await _db.SetProductPriceAsync(product.Id, 250m);

        var loaded = await CreateService().GetOrderByIdAsync(order.OrderId, user.Id);

        var item = Assert.Single(loaded.Items);

        Assert.Equal(100m, item.UnitPrice);
        Assert.Equal(200m, item.TotalPrice);
        Assert.Equal(200m, loaded.TotalAmount);

        await using var verification = _db.CreateContext();
        var storedItem = await verification.OrderItems.SingleAsync();

        Assert.Equal(100m, storedItem.UnitPrice);
    }

    [Fact]
    public async Task CreateOrder_ClearsCart()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await _db.AddCartItemAsync(user.Id, product.Id, 2);

        await CreateService().CreateOrderAsync(user.Id);

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.CartItems.ToListAsync());
    }

    [Fact]
    public async Task CreateOrder_DecreasesProductStock()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 10);

        await _db.AddCartItemAsync(user.Id, product.Id, 3);

        await CreateService().CreateOrderAsync(user.Id);

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == product.Id);

        Assert.Equal(7, stored.StockQuantity);
    }

    [Fact]
    public async Task CreateOrder_NotEnoughStock_ThrowsAndCreatesNoOrder()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var available = await _db.AddProductAsync(category.Id, "Keyboard", 10m, 10);
        var scarce = await _db.AddProductAsync(category.Id, "Monitor", 100m, 5);

        await _db.AddCartItemAsync(user.Id, available.Id, 2);
        await _db.AddCartItemAsync(user.Id, scarce.Id, 4);
        await _db.SetProductStockAsync(scarce.Id, 1);

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().CreateOrderAsync(user.Id));

        await using var verification = _db.CreateContext();

        Assert.Empty(await verification.Orders.ToListAsync());
        Assert.Empty(await verification.OrderItems.ToListAsync());
        Assert.Equal(2, await verification.CartItems.CountAsync());

        var availableStored = await verification.Products.SingleAsync(p => p.Id == available.Id);
        var scarceStored = await verification.Products.SingleAsync(p => p.Id == scarce.Id);

        Assert.Equal(10, availableStored.StockQuantity);
        Assert.Equal(1, scarceStored.StockQuantity);
    }

    [Fact]
    public async Task CreateOrder_FailureAfterChangesAreWritten_RollsBackEverything()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var keyboard = await _db.AddProductAsync(category.Id, "Keyboard", 10m, 10);
        var monitor = await _db.AddProductAsync(category.Id, "Monitor", 100m, 8);

        await _db.AddCartItemAsync(user.Id, keyboard.Id, 2);
        await _db.AddCartItemAsync(user.Id, monitor.Id, 3);

        var failingContext = _db.CreateContext(new FailAfterSaveInterceptor());
        var service = new OrderService(failingContext, NullLogger<OrderService>.Instance);

        await Assert.ThrowsAsync<SimulatedFailureException>(
            () => service.CreateOrderAsync(user.Id));

        await using var verification = _db.CreateContext();

        Assert.Empty(await verification.Orders.ToListAsync());
        Assert.Empty(await verification.OrderItems.ToListAsync());
        Assert.Equal(2, await verification.CartItems.CountAsync());

        var keyboardStored = await verification.Products.SingleAsync(p => p.Id == keyboard.Id);
        var monitorStored = await verification.Products.SingleAsync(p => p.Id == monitor.Id);

        Assert.Equal(10, keyboardStored.StockQuantity);
        Assert.Equal(8, monitorStored.StockQuantity);
    }

    [Fact]
    public async Task GetOrderById_OrderOfAnotherUser_ThrowsNotFound()
    {
        var owner = await _db.AddUserAsync("owner@test.local");
        var stranger = await _db.AddUserAsync("stranger@test.local");
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await _db.AddCartItemAsync(owner.Id, product.Id, 1);
        var order = await CreateService().CreateOrderAsync(owner.Id);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().GetOrderByIdAsync(order.OrderId, stranger.Id));
    }

    [Fact]
    public async Task GetOrderById_AfterProductIsDeleted_StillReturnsOrder()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, "Laptop", 100m, 10);

        await _db.AddCartItemAsync(user.Id, product.Id, 1);
        var order = await CreateService().CreateOrderAsync(user.Id);

        await new ProductService(_db.CreateContext()).DeleteAsync(product.Id);

        var loaded = await CreateService().GetOrderByIdAsync(order.OrderId, user.Id);
        var item = Assert.Single(loaded.Items);

        Assert.Equal("Laptop", item.ProductName);
        Assert.Equal("Pending", loaded.Status);
    }
}
