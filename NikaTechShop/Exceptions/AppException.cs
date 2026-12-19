namespace NikaTechShop.Exceptions
{
    // Base class for errors caused by the request (not by a bug in the server).
    // GlobalExceptionMiddleware turns StatusCode into the HTTP status of the response.
    public abstract class AppException : Exception
    {
        protected AppException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }

        public int StatusCode { get; }
    }
}
