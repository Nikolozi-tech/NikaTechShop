using NikaTechShop.Exceptions;
using System.Net;
using System.Text.Json;

namespace NikaTechShop.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                context.Response.StatusCode = 404;

                await WriteResponseAsync(context, 404, ex.Message);
            }
            catch (BadRequestException ex)
            {
                context.Response.StatusCode = 400;

                await WriteResponseAsync(context, 400, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An exception Error occurred");

                context.Response.StatusCode = 500;

                await WriteResponseAsync(context, 500, "An exception Error occurred");
            }

        }

        private static async Task WriteResponseAsync (HttpContext context, int statuscode, string message)
        {
            context.Response.ContentType = "Application Json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                statuscode,
                message
            }));
        }
    }
}
