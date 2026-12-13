using CafeLatte.Application.Common;
using Xunit;

namespace CafeLatte.Tests.Unit.Application.Common
{
    public class CommandResponseTests
    {
        [Fact]
        public void Constructor_WithData_ShouldSetDefaultMessage()
        {
            // Arrange
            const string data = "Test Data";
            string? message = null;

            // Act
            var response = new CommandResponse<string>(data, message);

            // Assert
            Assert.True(response.IsSuccess, "IsSuccess should be true when initialized with data.");
            Assert.Equal(data, response.Data);
            Assert.Null(response.Message);
        }

        [Fact]
        public void Constructor_WithDataAndMessage_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var data = "Test Data";
            var message = "Operation succeeded.";

            // Act
            var response = new CommandResponse<string>(data, message);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Equal(data, response.Data);
            Assert.Equal(message, response.Message);
        }

        [Fact]
        public void Constructor_WithMessage_ShouldSetFailureProperties()
        {
            // Arrange
            var message = "Operation failed.";

            // Act
            var response = new CommandResponse<string>(message);

            // Assert
            Assert.False(response.IsSuccess);
            Assert.Null(response.Data);
            Assert.Equal(message, response.Message);
        }

        [Fact]
        public void Success_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var data = "Test Data";
            var message = "Success message.";

            // Act
            var response = CommandResponse<string>.Success(data, message);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Equal(data, response.Data);
            Assert.Equal(message, response.Message);
        }

        [Fact]
        public void Failure_ShouldReturnFailedResponse()
        {
            // Arrange
            var message = "Failure message.";

            // Act
            var response = CommandResponse<string>.Failure(message);

            // Assert
            Assert.False(response.IsSuccess);
            Assert.Null(response.Data);
            Assert.Equal(message, response.Message);
        }
    }
}