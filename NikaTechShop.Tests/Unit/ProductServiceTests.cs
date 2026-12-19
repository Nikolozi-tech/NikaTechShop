using Microsoft.EntityFrameworkCore;
using NikaTechShop.DTO.Products;
using NikaTechShop.Exceptions;
using NikaTechShop.Services.Products;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Unit;

public class ProductServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose()
    {
        _db.Dispose();
    }

    private ProductService CreateService()
    {
        return new ProductService(_db.CreateContext());
    }

    private static ProductRequest Request(
        int categoryId,
        string name = "Headset",
        decimal price = 89.90m,
        int stock = 15)
    {
        return new ProductRequest
        {
            Name = name,
            Description = "Wireless headset",
            Price = price,
            StockQuantity = stock,
            CategoryId = categoryId
        };
    }

    [Fact]
    public async Task GetById_ExistingProduct_ReturnsProduct()
    {
        var category = await _db.AddCategoryAsync("Laptops");
        var product = await _db.AddProductAsync(category.Id, "Dell XPS", 1500m, 7);

        var result = await CreateService().GetByIdAsync(product.Id);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Dell XPS", result.Name);
        Assert.Equal(1500m, result.Price);
        Assert.Equal(7, result.StockQuantity);
        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal("Laptops", result.CategoryName);
    }

    [Fact]
    public async Task GetById_NonExistingProduct_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAll_ProductsExist_ReturnsProductList()
    {
        var category = await _db.AddCategoryAsync("Accessories");
        await _db.AddProductAsync(category.Id, "Keyboard", 40m, 10);
        await _db.AddProductAsync(category.Id, "Mouse", 25m, 10);
        await _db.AddProductAsync(category.Id, "Monitor", 300m, 10);

        var result = await CreateService().GetPagedAsync(new ProductQueryParameters());

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.Items.Count);
        Assert.Contains(result.Items, p => p.Name == "Keyboard");
        Assert.Contains(result.Items, p => p.Name == "Mouse");
        Assert.Contains(result.Items, p => p.Name == "Monitor");
    }

    [Fact]
    public async Task GetAll_SearchAndPriceFilter_ReturnsOnlyMatchingProducts()
    {
        var category = await _db.AddCategoryAsync("Accessories");
        await _db.AddProductAsync(category.Id, "Gaming Mouse", 80m, 10);
        await _db.AddProductAsync(category.Id, "Office Mouse", 15m, 10);
        await _db.AddProductAsync(category.Id, "Keyboard", 60m, 10);

        var result = await CreateService().GetPagedAsync(new ProductQueryParameters
        {
            Search = "Mouse",
            MinPrice = 50m
        });

        var item = Assert.Single(result.Items);
        Assert.Equal("Gaming Mouse", item.Name);
    }

    [Fact]
    public async Task Create_NewProduct_IsSavedAndReturnedWithCategoryName()
    {
        var category = await _db.AddCategoryAsync("Accessories");

        var created = await CreateService().CreateAsync(Request(category.Id));

        Assert.Equal("Accessories", created.CategoryName);

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == created.Id);

        Assert.Equal("Headset", stored.Name);
        Assert.Equal("Wireless headset", stored.Description);
        Assert.Equal(89.90m, stored.Price);
        Assert.Equal(15, stored.StockQuantity);
        Assert.Equal(category.Id, stored.CategoryId);
    }

    [Fact]
    public async Task Create_NonExistingCategory_ThrowsBadRequest()
    {
        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().CreateAsync(Request(categoryId: 999)));

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.Products.ToListAsync());
    }

    [Fact]
    public async Task Update_ExistingProduct_ChangesData()
    {
        var oldCategory = await _db.AddCategoryAsync("Laptops");
        var newCategory = await _db.AddCategoryAsync("Gaming");
        var product = await _db.AddProductAsync(oldCategory.Id, "Old name", 100m, 10);

        var updated = await CreateService().UpdateAsync(
            product.Id,
            Request(newCategory.Id, "New name", 999m, 3));

        Assert.Equal("Gaming", updated.CategoryName);

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == product.Id);

        Assert.Equal("New name", stored.Name);
        Assert.Equal(999m, stored.Price);
        Assert.Equal(3, stored.StockQuantity);
        Assert.Equal(newCategory.Id, stored.CategoryId);
    }

    [Fact]
    public async Task Update_NonExistingCategory_ThrowsBadRequestAndKeepsProduct()
    {
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, "Laptop");

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().UpdateAsync(product.Id, Request(categoryId: 999)));

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == product.Id);

        Assert.Equal(category.Id, stored.CategoryId);
        Assert.Equal("Laptop", stored.Name);
    }

    [Fact]
    public async Task Update_NonExistingProduct_ThrowsNotFound()
    {
        var category = await _db.AddCategoryAsync();

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().UpdateAsync(999, Request(category.Id)));
    }

    [Fact]
    public async Task Delete_ExistingProduct_HidesItButKeepsTheRow()
    {
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await CreateService().DeleteAsync(product.Id);

        await using var verification = _db.CreateContext();

        // The query filter hides it...
        Assert.False(await verification.Products.AnyAsync(p => p.Id == product.Id));

        // ...but the row is still there for order history.
        var stored = await verification.Products
            .IgnoreQueryFilters()
            .SingleAsync(p => p.Id == product.Id);
        Assert.True(stored.IsDeleted);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().GetByIdAsync(product.Id));
    }

    [Fact]
    public async Task Delete_ProductInCart_RemovesItFromCarts()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await _db.AddCartItemAsync(user.Id, product.Id, 2);

        await CreateService().DeleteAsync(product.Id);

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.CartItems.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task Delete_NonExistingProduct_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().DeleteAsync(999));
    }

    [Fact]
    public async Task StockQuantity_ChangedByAnotherRequest_ThrowsConcurrencyException()
    {
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 10);

        await using var firstRequest = _db.CreateContext();
        var tracked = await firstRequest.Products.SingleAsync(p => p.Id == product.Id);

        // Another request sells 3 items after the first one read the stock.
        await _db.SetProductStockAsync(product.Id, 7);

        // The first request still thinks the stock is 10.
        tracked.StockQuantity -= 2;

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => firstRequest.SaveChangesAsync());

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == product.Id);
        Assert.Equal(7, stored.StockQuantity);
    }
}
