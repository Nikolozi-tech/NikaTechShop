
using System.Text.Json;
using NikaTechShop.DTO.Common;
using NikaTechShop.Exceptions;

namespace NikaTechShop.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
                await HandleExceptionAsync(
                    context, ex, StatusCodes.Status404NotFound);
            }
            catch (BadRequestException ex)
            {
                await HandleExceptionAsync(
                    context, ex, StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(
                    context, ex, StatusCodes.Status500InternalServerError);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception,
            int statusCode)
        {
            var userId = context.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var endpoint = context.GetEndpoint()?.DisplayName
                ?? "Unknown endpoint";

            var logLevel = statusCode == 500
                ? LogLevel.Error
                : LogLevel.Warning;

            _logger.Log(
                logLevel,
                exception,
                "Request failed. StatusCode: {StatusCode}, " +
                "Method: {Method}, Path: {Path}, Endpoint: {Endpoint}, " +
                "UserId: {UserId}, ErrorType: {ErrorType}, Reason: {Reason}",
                statusCode,
                context.Request.Method,
                context.Request.Path,
                endpoint,
                userId ?? "Anonymous",
                exception.GetType().Name,
                exception.Message);

            if (context.Response.HasStarted)
                throw exception;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = ApiResponse<object>.ErrorResponse(
                statusCode == 500
                    ? "An unexpected error occurred."
                    : exception.Message);

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
