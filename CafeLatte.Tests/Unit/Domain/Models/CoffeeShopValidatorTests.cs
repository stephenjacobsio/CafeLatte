using CafeLatte.Domain.Exceptions;
using CafeLatte.Domain.Models;

namespace CafeLatte.Tests.Unit.Domain.Models
{
    public class CoffeeShopValidatorTests
    {
        [Fact]
        public void Validate_ShouldThrowException_WhenNameIsInvalid()
        {
            // Arrange
            var invalidName = " ";

            // Act & Assert
            var exception = Assert.Throws<InvalidCoffeeShopException>(() =>
                CoffeeShopValidator.Validate(invalidName, "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20), 4.5));

            Assert.Equal("Name is required.", exception.Message);
        }

        [Fact]
        public void Validate_ShouldThrowException_WhenAddressIsInvalid()
        {
            // Arrange
            var invalidAddress = " ";

            // Act & Assert
            var exception = Assert.Throws<InvalidCoffeeShopException>(() =>
                CoffeeShopValidator.Validate("Valid Name", invalidAddress, TimeSpan.FromHours(8), TimeSpan.FromHours(20), 4.5));

            Assert.Equal("Address is required.", exception.Message);
        }

        [Fact]
        public void Validate_ShouldThrowException_WhenOpeningTimeIsAfterClosingTime()
        {
            // Act & Assert
            var exception = Assert.Throws<InvalidCoffeeShopException>(() =>
                CoffeeShopValidator.Validate("Valid Name", "123 Main St", TimeSpan.FromHours(20), TimeSpan.FromHours(8), 4.5));

            Assert.Equal("Opening time must be before closing time.", exception.Message);
        }

        [Fact]
        public void Validate_ShouldThrowException_WhenRatingIsOutOfRange()
        {
            // Act & Assert
            var exception = Assert.Throws<InvalidCoffeeShopException>(() =>
                CoffeeShopValidator.Validate("Valid Name", "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20), -1));

            Assert.Equal("Rating must be between 0 and 5.", exception.Message);
        }

        [Fact]
        public void Validate_ShouldNotThrowException_WhenAllPropertiesAreValid()
        {
            // Arrange
            var validName = "Valid Name";
            var validAddress = "123 Main St";
            var validOpeningTime = TimeSpan.FromHours(8);
            var validClosingTime = TimeSpan.FromHours(20);
            var validRating = 4.5;

            // Act & Assert
            var exception = Record.Exception(() =>
                CoffeeShopValidator.Validate(validName, validAddress, validOpeningTime, validClosingTime, validRating));

            Assert.Null(exception);
        }
    }
}