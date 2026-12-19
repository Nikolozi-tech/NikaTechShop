using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
            // If the response has already started it cannot be replaced,
            // so the exception goes up unchanged and keeps its stack trace.
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message) = MapException(exception);

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? "Anonymous";

            var endpoint = context.GetEndpoint()?.DisplayName
                ?? "Unknown endpoint";

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "Unhandled error. Method: {Method}, Path: {Path}, " +
                    "Endpoint: {Endpoint}, UserId: {UserId}",
                    context.Request.Method,
                    context.Request.Path,
                    endpoint,
                    userId);
            }
            else
            {
                // An expected error caused by the request: a warning without a stack trace is enough.
                _logger.LogWarning(
                    "Request failed. StatusCode: {StatusCode}, Method: {Method}, " +
                    "Path: {Path}, Endpoint: {Endpoint}, UserId: {UserId}, " +
                    "ErrorType: {ErrorType}, Reason: {Reason}",
                    statusCode,
                    context.Request.Method,
                    context.Request.Path,
                    endpoint,
                    userId,
                    exception.GetType().Name,
                    exception.Message);
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            // WriteAsJsonAsync uses the same JSON settings as the controllers (camelCase).
            // JsonSerializer.Serialize with default options would write PascalCase.
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.ErrorResponse(message));
        }

        private static (int StatusCode, string Message) MapException(Exception exception)
        {
            return exception switch
            {
                AppException appException =>
                    (appException.StatusCode, appException.Message),

                // Product.StockQuantity is a concurrency token: two requests changed the same row.
                DbUpdateConcurrencyException =>
                    (StatusCodes.Status409Conflict,
                     "The data was changed by another request. Please reload and try again."),

                // SQL Server unique index violation (2601, 2627), e.g. two registrations with one email at once.
                DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
                    (StatusCodes.Status409Conflict,
                     "A record with the same unique value already exists."),

                // Never send internal error details to the client.
                _ => (StatusCodes.Status500InternalServerError,
                      "An unexpected error occurred.")
            };
        }
    }
}
