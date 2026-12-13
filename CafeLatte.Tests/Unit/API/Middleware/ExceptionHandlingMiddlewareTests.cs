using CafeLatte.API.Middleware;
using CafeLatte.API.Middleware.Helpers;
using CafeLatte.API.Middleware.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace CafeLatte.Tests.Unit.API.Middleware
{
    public class ExceptionHandlingMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_ShouldLogAndHandleException()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mapperMock = new Mock<IExceptionToStatusCodeMapper>();
            var responseBuilderMock = new Mock<IErrorResponseBuilder>();

            mapperMock.Setup(m => m.GetStatusCode(It.IsAny<Exception>())).Returns(500);
            responseBuilderMock.Setup(r => r.Build(It.IsAny<Exception>(), true,true, 500, It.IsAny<string>()))
                .Returns(new ErrorResponse
                {
                    StatusCode = 500,
                    Message = "Test Exception",
                    StackTrace = "Test Stack Trace",
                    CorrelationId = "Test Correlation Id"
                });

            var middleware = new ExceptionHandlingMiddleware(
                _ => throw new Exception("Test Exception"),
                loggerMock.Object,
                Mock.Of<IWebHostEnvironment>(e => e.EnvironmentName == "Development"),
                mapperMock.Object,
                responseBuilderMock.Object);

            var context = new DefaultHttpContext();
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(500, context.Response.StatusCode);
        }
    }
}