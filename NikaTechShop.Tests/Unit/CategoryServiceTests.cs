using Microsoft.EntityFrameworkCore;
using NikaTechShop.DTO.Categories;
using NikaTechShop.Exceptions;
using NikaTechShop.Services.Categories;
using NikaTechShop.Services.Products;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Unit;

public class CategoryServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose()
    {
        _db.Dispose();
    }

    private CategoryService CreateService()
    {
        return new CategoryService(_db.CreateContext());
    }

    [Fact]
    public async Task Create_NewName_TrimsAndSavesCategory()
    {
        var created = await CreateService().CreateAsync(new CategoryRequest { Name = "  Laptops  " });

        Assert.Equal("Laptops", created.Name);

        var stored = await CreateService().GetByIdAsync(created.Id);
        Assert.Equal("Laptops", stored.Name);
    }

    [Fact]
    public async Task Create_DuplicateName_ThrowsConflict()
    {
        await _db.AddCategoryAsync("Laptops");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateService().CreateAsync(new CategoryRequest { Name = "Laptops" }));
    }

    [Fact]
    public async Task Update_ToNameOfAnotherCategory_ThrowsConflict()
    {
        await _db.AddCategoryAsync("Laptops");
        var phones = await _db.AddCategoryAsync("Phones");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateService().UpdateAsync(phones.Id, new CategoryRequest { Name = "Laptops" }));
    }

    [Fact]
    public async Task GetById_NonExistingCategory_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().GetByIdAsync(999));
    }

    [Fact]
    public async Task Delete_EmptyCategory_RemovesIt()
    {
        var category = await _db.AddCategoryAsync();

        await CreateService().DeleteAsync(category.Id);

        await using var verification = _db.CreateContext();
        Assert.Empty(await verification.Categories.ToListAsync());
    }

    [Fact]
    public async Task Delete_CategoryWithProducts_ThrowsConflict()
    {
        var category = await _db.AddCategoryAsync();
        await _db.AddProductAsync(category.Id);

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateService().DeleteAsync(category.Id));
    }

    [Fact]
    public async Task Delete_CategoryWithOnlyDeletedProducts_StillThrowsConflict()
    {
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await new ProductService(_db.CreateContext()).DeleteAsync(product.Id);

        // The soft-deleted row still references the category, so the database would refuse.
        await Assert.ThrowsAsync<ConflictException>(
            () => CreateService().DeleteAsync(category.Id));
    }
}
