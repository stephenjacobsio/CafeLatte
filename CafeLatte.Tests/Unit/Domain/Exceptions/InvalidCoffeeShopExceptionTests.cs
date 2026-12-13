using CafeLatte.Domain.Exceptions;

namespace CafeLatte.Tests.Unit.Domain.Exceptions
{
    public class InvalidCoffeeShopExceptionTests
    {
        [Fact]
        public void Constructor_ShouldSetMessage()
        {
            // Arrange
            const string message = "Test message";

            // Act
            var exception = new InvalidCoffeeShopException(message);

            // Assert
            Assert.Equal(message, exception.Message);
        }

        [Fact]
        public void Constructor_WithInnerException_ShouldSetProperties()
        {
            // Arrange
            const string message = "Test message";
            var innerException = new Exception("Inner exception");

            // Act
            var exception = new InvalidCoffeeShopException(message, innerException);

            // Assert
            Assert.Equal(message, exception.Message);
            Assert.Equal(innerException, exception.InnerException);
        }
    }
}