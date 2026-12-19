using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NikaTechShop.Exceptions;
using NikaTechShop.Middleware;

namespace NikaTechShop.Tests.Unit;

public class GlobalExceptionMiddlewareTests
{
    private static async Task<(int StatusCode, JsonElement Body)> RunAsync(Exception exception)
    {
        var middleware = new GlobalExceptionMiddleware(
            _ => throw exception,
            NullLogger<GlobalExceptionMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        var body = await JsonDocument.ParseAsync(context.Response.Body);

        return (context.Response.StatusCode, body.RootElement.Clone());
    }

    [Fact]
    public async Task NotFoundException_Returns404WithCamelCaseApiResponse()
    {
        var (statusCode, body) = await RunAsync(new NotFoundException("Product was not found."));

        Assert.Equal(StatusCodes.Status404NotFound, statusCode);

        // camelCase like every controller response (not "Success"/"Message").
        Assert.False(body.GetProperty("success").GetBoolean());
        Assert.Equal("Product was not found.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task ConflictException_Returns409()
    {
        var (statusCode, _) = await RunAsync(new ConflictException("Already exists."));

        Assert.Equal(StatusCodes.Status409Conflict, statusCode);
    }

    [Fact]
    public async Task ConcurrencyException_Returns409()
    {
        var (statusCode, _) = await RunAsync(new DbUpdateConcurrencyException("Row changed."));

        Assert.Equal(StatusCodes.Status409Conflict, statusCode);
    }

    [Fact]
    public async Task UnexpectedException_Returns500WithoutInternalDetails()
    {
        var (statusCode, body) = await RunAsync(
            new InvalidOperationException("Connection string: Server=secret"));

        Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
        Assert.Equal("An unexpected error occurred.", body.GetProperty("message").GetString());
    }
}
