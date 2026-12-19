using NikaTechShop.DTO.Carts;
using NikaTechShop.Exceptions;
using NikaTechShop.Services.Carts;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Unit;

public class CartServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose()
    {
        _db.Dispose();
    }

    private CartService CreateService()
    {
        return new CartService(_db.CreateContext());
    }

    private static AddToCartRequest Request(int productId, int quantity)
    {
        return new AddToCartRequest { ProductId = productId, Quantity = quantity };
    }

    [Fact]
    public async Task AddToCart_NewProduct_AddsItemToCart()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, "Laptop", 1000m, 10);

        var cart = await CreateService().AddToCartAsync(user.Id, Request(product.Id, 2));

        var item = Assert.Single(cart.Items);

        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal("Laptop", item.ProductName);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(2000m, item.TotalPrice);
        Assert.Equal(2000m, cart.TotalAmount);
    }

    [Fact]
    public async Task AddToCart_ExistingProduct_IncreasesQuantity()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 10);

        await CreateService().AddToCartAsync(user.Id, Request(product.Id, 2));
        var cart = await CreateService().AddToCartAsync(user.Id, Request(product.Id, 3));

        var item = Assert.Single(cart.Items);

        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public async Task AddToCart_NonExistingProduct_ThrowsNotFoundAndCartStaysEmpty()
    {
        var user = await _db.AddUserAsync();

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().AddToCartAsync(user.Id, Request(999, 1)));

        var cart = await CreateService().GetCartAsync(user.Id);
        Assert.Empty(cart.Items);
    }

    [Fact]
    public async Task AddToCart_NotEnoughStock_ThrowsBadRequestAndCartStaysEmpty()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 3);

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().AddToCartAsync(user.Id, Request(product.Id, 5)));

        var cart = await CreateService().GetCartAsync(user.Id);
        Assert.Empty(cart.Items);
    }

    [Fact]
    public async Task AddToCart_TotalQuantityExceedsStock_ThrowsBadRequestAndKeepsQuantity()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 3);

        await CreateService().AddToCartAsync(user.Id, Request(product.Id, 2));

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().AddToCartAsync(user.Id, Request(product.Id, 2)));

        var cart = await CreateService().GetCartAsync(user.Id);
        var item = Assert.Single(cart.Items);

        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public async Task UpdateCartItem_MoreThanStock_ThrowsBadRequest()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id, stock: 4);

        await CreateService().AddToCartAsync(user.Id, Request(product.Id, 1));

        await Assert.ThrowsAsync<BadRequestException>(
            () => CreateService().UpdateCartItemAsync(user.Id, product.Id, 5));
    }

    [Fact]
    public async Task RemoveCartItem_ExistingItem_RemovesItFromCart()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await CreateService().AddToCartAsync(user.Id, Request(product.Id, 1));

        var cart = await CreateService().RemoveCartItemAsync(user.Id, product.Id);

        Assert.Empty(cart.Items);
    }

    [Fact]
    public async Task RemoveCartItem_ItemNotInCart_ThrowsNotFound()
    {
        var user = await _db.AddUserAsync();
        var category = await _db.AddCategoryAsync();
        var product = await _db.AddProductAsync(category.Id);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().RemoveCartItemAsync(user.Id, product.Id));
    }

    [Fact]
    public async Task GetCart_DoesNotReturnItemsOfOtherUsers()
    {
        var firstUser = await _db.AddUserAsync("first@test.local");
        var secondUser = await _db.AddUserAsync("second@test.local");
        var category = await _db.AddCategoryAsync();
        var laptop = await _db.AddProductAsync(category.Id, "Laptop", 1000m, 10);
        var mouse = await _db.AddProductAsync(category.Id, "Mouse", 20m, 10);

        await CreateService().AddToCartAsync(firstUser.Id, Request(laptop.Id, 1));
        await CreateService().AddToCartAsync(secondUser.Id, Request(mouse.Id, 4));

        var firstCart = await CreateService().GetCartAsync(firstUser.Id);
        var secondCart = await CreateService().GetCartAsync(secondUser.Id);

        var firstItem = Assert.Single(firstCart.Items);
        var secondItem = Assert.Single(secondCart.Items);

        Assert.Equal(laptop.Id, firstItem.ProductId);
        Assert.Equal(mouse.Id, secondItem.ProductId);
        Assert.NotEqual(firstCart.CartId, secondCart.CartId);
        Assert.DoesNotContain(firstCart.Items, i => i.ProductId == mouse.Id);
        Assert.DoesNotContain(secondCart.Items, i => i.ProductId == laptop.Id);
    }
}
