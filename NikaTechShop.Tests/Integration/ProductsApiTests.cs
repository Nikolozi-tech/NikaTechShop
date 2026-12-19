using System.Net;
using System.Net.Http.Json;
using NikaTechShop.Tests.Infrastructure;

namespace NikaTechShop.Tests.Integration;

public class ProductsApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ProductsApiTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static HttpRequestMessage CreateRequest(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);

        if (method is "POST" or "PUT")
        {
            request.Content = JsonContent.Create(new { });
        }

        return request;
    }

    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_ExistingProduct_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/products/{_factory.ProductId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_NonExistingProduct_ReturnsNotFound()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", "/api/cart")]
    [InlineData("GET", "/api/orders/my")]
    [InlineData("GET", "/api/auth/me")]
    [InlineData("GET", "/api/users")]
    [InlineData("POST", "/api/products")]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized(
        string method,
        string url)
    {
        var client = _factory.CreateClient();

        var response = await client.SendAsync(CreateRequest(method, url));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", "/api/users")]
    [InlineData("PUT", "/api/users/1/role")]
    [InlineData("POST", "/api/products")]
    [InlineData("PUT", "/api/products/1")]
    [InlineData("DELETE", "/api/products/1")]
    [InlineData("POST", "/api/categories")]
    public async Task AdminEndpoint_AsCustomer_ReturnsForbidden(
        string method,
        string url)
    {
        var client = await _factory.CreateAuthenticatedClientAsync(
            ApiFactory.CustomerEmail);

        var response = await client.SendAsync(CreateRequest(method, url));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_AsAdmin_ReturnsOk()
    {
        var client = await _factory.CreateAuthenticatedClientAsync(
            ApiFactory.AdminEmail);

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
