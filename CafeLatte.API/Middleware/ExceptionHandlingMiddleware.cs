using System.Text.Json;
using System.Text.Json.Serialization;
using CafeLatte.API.Middleware.Helpers;

namespace CafeLatte.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IExceptionToStatusCodeMapper _statusCodeMapper;
        private readonly IErrorResponseBuilder _responseBuilder;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment env,
            IExceptionToStatusCodeMapper statusCodeMapper,
            IErrorResponseBuilder responseBuilder)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _statusCodeMapper = statusCodeMapper ?? throw new ArgumentNullException(nameof(statusCodeMapper));
            _responseBuilder = responseBuilder ?? throw new ArgumentNullException(nameof(responseBuilder));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var statusCode = _statusCodeMapper.GetStatusCode(ex);
                var correlationId = context.TraceIdentifier;
                var isDevelopment = _env.IsDevelopment();
                var includeDetails = isDevelopment;

                _logger.LogError(ex, "An unhandled exception occurred. Path: {Path}, CorrelationId: {CorrelationId}, StatusCode: {StatusCode}",
                    context.Request.Path, correlationId, statusCode);

                var errorResponse = _responseBuilder.Build(ex, isDevelopment, includeDetails ,statusCode, correlationId);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                }));
            }
        }
    }
}