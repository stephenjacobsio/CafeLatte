using CafeLatte.API.Middleware.Models;

namespace CafeLatte.API.Middleware.Helpers
{
    public interface IErrorResponseBuilder
    {
        /// <summary>
        /// Builds an error response for the given exception.
        /// </summary>
        /// <param name="exception">The exception that occurred.</param>
        /// <param name="isDevelopment"></param>
        /// <param name="includeDetails">Whether to include stack trace details in the response.</param>
        /// <param name="statusCode">The HTTP status code for the response.</param>
        /// <param name="correlationId">A unique identifier for the request.</param>
        /// <returns>An instance of <see cref="ErrorResponse"/>.</returns>
        ErrorResponse Build(Exception exception, bool isDevelopment, bool includeDetails, int statusCode, string correlationId);
    }
}