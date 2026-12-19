using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NikaTechShop.DTO.Auth;
using NikaTechShop.DTO.Categories;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Orders;
using NikaTechShop.DTO.Products;
using NikaTechShop.DTO.Users;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Integration;

public class ApiBehaviorTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ApiBehaviorTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task Login_EmptyBody_ReturnsValidationErrorsGroupedByField()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await ReadJsonAsync(response);
        var fields = body.GetProperty("errors")
            .EnumerateObject()
            .Select(p => p.Name)
            .ToList();

        Assert.False(body.GetProperty("success").GetBoolean());
        Assert.Contains(fields, f => f.Equals("Email", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(fields, f => f.Equals("Password", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorizedApiResponse()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { Email = ApiFactory.CustomerEmail, Password = "WrongPassword!1" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var body = await ReadJsonAsync(response);
        Assert.Equal("Invalid email or password.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task GetProducts_MinPriceGreaterThanMaxPrice_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products?minPrice=500&maxPrice=100");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCategory_AsAdmin_ReturnsCreatedAndDuplicateReturnsConflict()
    {
        var client = await _factory.CreateAuthenticatedClientAsync(ApiFactory.AdminEmail);

        var created = await client.PostAsJsonAsync("/api/categories", new { Name = "Monitors" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var body = await created.Content.ReadFromJsonAsync<ApiResponse<CategoryResponse>>();
        Assert.Equal($"/api/categories/{body!.Data!.Id}", created.Headers.Location!.AbsolutePath);

        var duplicate = await client.PostAsJsonAsync("/api/categories", new { Name = "Monitors" });

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task UpdateOwnRole_AsAdmin_ReturnsBadRequest()
    {
        var client = await _factory.CreateAuthenticatedClientAsync(ApiFactory.AdminEmail);

        var me = await client.GetFromJsonAsync<ApiResponse<UserResponse>>("/api/auth/me");

        var response = await client.PutAsJsonAsync(
            $"/api/users/{me!.Data!.Id}/role",
            new { Role = "Customer" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_ValidTokens_ReturnsNewTokensAndOldRefreshTokenStopsWorking()
    {
        var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { Email = ApiFactory.CustomerEmail, ApiFactory.Password });
        var tokens = (await login.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>())!.Data!;

        var refreshRequest = new { tokens.Token, tokens.RefreshToken };

        var first = await client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);
        var second = await client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
    }

    [Fact]
    public async Task Checkout_AddToCartThenOrder_CreatesOrderAndDecreasesStock()
    {
        var client = await _factory.CreateAuthenticatedClientAsync(ApiFactory.CustomerEmail);

        var before = await client.GetFromJsonAsync<ApiResponse<ProductResponse>>(
            $"/api/products/{_factory.ProductId}");

        var addToCart = await client.PostAsJsonAsync(
            "/api/cart",
            new { ProductId = _factory.ProductId, Quantity = 2 });

        Assert.Equal(HttpStatusCode.OK, addToCart.StatusCode);

        var orderResponse = await client.PostAsync("/api/orders", null);

        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);

        var order = (await orderResponse.Content.ReadFromJsonAsync<ApiResponse<OrderResponse>>())!.Data!;
        var after = await client.GetFromJsonAsync<ApiResponse<ProductResponse>>(
            $"/api/products/{_factory.ProductId}");

        Assert.Equal("Pending", order.Status);
        Assert.Equal(2400m, order.TotalAmount);
        Assert.Equal(before!.Data!.StockQuantity - 2, after!.Data!.StockQuantity);
    }

    [Fact]
    public async Task Health_DatabaseReachable_ReturnsHealthy()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
