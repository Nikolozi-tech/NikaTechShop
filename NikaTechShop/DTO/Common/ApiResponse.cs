using System.Text.Json.Serialization;

namespace NikaTechShop.DTO.Common
{
    // Every endpoint, the validation filter and GlobalExceptionMiddleware
    // return this shape, so the client always reads the same JSON.
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        // Validation errors grouped by field. Left out of the JSON when there are none.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IDictionary<string, string[]>? Errors { get; set; }

        public static ApiResponse<T> SuccessResponse(
            T? data,
            string message)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> ErrorResponse(
            string message,
            IDictionary<string, string[]>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = errors
            };
        }
    }
}
