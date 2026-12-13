namespace CafeLatte.API.Middleware.Models;

public interface IErrorResponse
{
    int StatusCode { get; }
    string Message { get; }
    string? StackTrace { get; }
    string CorrelationId { get; }
}