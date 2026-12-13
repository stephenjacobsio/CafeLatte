using CafeLatte.API.Middleware.Models;

namespace CafeLatte.API.Middleware.Helpers
{
    /// <summary>
    /// Implementation of the <see cref="IErrorResponseBuilder"/> interface.
    /// </summary>
    public class ErrorResponseBuilder : IErrorResponseBuilder
    {
        public ErrorResponse Build(Exception exception, bool isDevelopment, bool includeDetails, int statusCode, string correlationId)
        {
            return new ErrorResponse
            {
                StatusCode = statusCode,
                Message = exception.Message,
                StackTrace = includeDetails ? exception.StackTrace : null,
                CorrelationId = correlationId,
                IsDevelopment = isDevelopment
            };
        }
    }
}