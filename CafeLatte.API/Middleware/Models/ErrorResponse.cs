namespace CafeLatte.API.Middleware.Models
{
    /// <summary>
    /// Represents a structured error response.
    /// </summary>
    public class ErrorResponse : IErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string CorrelationId { get; set; } = string.Empty;
        
        /// <summary>
        /// Indicates if the error response is generated in development mode.
        /// </summary>
        public bool IsDevelopment { get; set; }
    }
}