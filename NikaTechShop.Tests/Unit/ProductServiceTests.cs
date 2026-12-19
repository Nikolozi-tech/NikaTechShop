using Microsoft.EntityFrameworkCore;
using NikaTechShop.DTO;
using NikaTechShop.Models;
using NikaTechShop.Services;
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

    [Fact]
    public async Task GetById_ExistingProduct_ReturnsProduct()
    {
        var category = await _db.AddCategoryAsync("Laptops");
        var product = await _db.AddProductAsync(category.Id, "Dell XPS", 1500m, 7);

        var result = await CreateService().GetProductByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Dell XPS", result.Name);
        Assert.Equal(1500m, result.Price);
        Assert.Equal(7, result.StockQuantity);
        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal("Laptops", result.CategoryName);
    }

    [Fact]
    public async Task GetById_NonExistingProduct_ReturnsNull()
    {
        var result = await CreateService().GetProductByIdAsync(999);

        Assert.Null(result);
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
    public async Task Create_NewProduct_IsSavedToDatabase()
    {
        var category = await _db.AddCategoryAsync("Accessories");

        var product = new Product
        {
            Name = "Headset",
            Description = "Wireless headset",
            Price = 89.90m,
            StockQuantity = 15,
            CategoryId = category.Id
        };

        var created = await CreateService().CreateProductAsync(product);

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == created.Id);

        Assert.Equal("Headset", stored.Name);
        Assert.Equal("Wireless headset", stored.Description);
        Assert.Equal(89.90m, stored.Price);
        Assert.Equal(15, stored.StockQuantity);
        Assert.Equal(category.Id, stored.CategoryId);
    }

    [Fact]
    public async Task Create_NonExistingCategory_ThrowsArgumentException()
    {
        var product = new Product
        {
            Name = "Headset",
            Description = "Wireless headset",
            Price = 89.90m,
            StockQuantity = 15,
            CategoryId = 999
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().CreateProductAsync(product));

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.Products.ToListAsync());
    }

    [Fact]
    public async Task Update_ExistingProduct_ChangesData()
    {
        var oldCategory = await _db.AddCategoryAsync("Laptops");
        var newCategory = await _db.AddCategoryAsync("Gaming");
        var product = await _db.AddProductAsync(oldCategory.Id, "Old name", 100m, 10);

        var changes = new Product
        {
            Name = "New name",
            Description = "New description",
            Price = 999m,
            StockQuantity = 3,
            CategoryId = newCategory.Id
        };

        var updated = await CreateService().UpdateProductAsync(product.Id, changes);

        Assert.True(updated);

        await using var verification = _db.CreateContext();
        var stored = await verification.Products.SingleAsync(p => p.Id == product.Id);

        Assert.Equal("New name", stored.Name);
        Assert.Equal("New description", stored.Description);
        Assert.Equal(999m, stored.Price);
        Assert.Equal(3, stored.StockQuantity);
        Assert.Equal(newCategory.Id, stored.CategoryId);
    }

    [Fact]
    public async Task Update_NonExistingProduct_ReturnsFalse()
    {
        var category = await _db.AddCategoryAsync();

        var changes = new Product
        {
            Name = "Name",
            Description = "Description",
            Price = 10m,
            StockQuantity = 1,
            CategoryId = category.Id
        };

        var updated = await CreateService().UpdateProductAsync(999, changes);

        Assert.False(updated);
    }

    [Fact]
    public async Task Delete_ExistingProduct_RemovesItFromDatabase()
    {
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        var deleted = await CreateService().DeleteProductAsync(product.Id);

        Assert.True(deleted);

        await using var verification = _db.CreateContext();
        Assert.False(await verification.Products.AnyAsync(p => p.Id == product.Id));
    }

    [Fact]
    public async Task Delete_NonExistingProduct_ReturnsFalse()
    {
        var deleted = await CreateService().DeleteProductAsync(999);

        Assert.False(deleted);
    }
}
