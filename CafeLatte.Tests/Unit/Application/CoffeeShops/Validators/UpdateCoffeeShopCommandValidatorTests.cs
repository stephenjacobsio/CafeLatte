using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Validators
{
    public class UpdateCoffeeShopCommandValidatorTests
    {
        private readonly UpdateCoffeeShopCommandValidator _validator;

        public UpdateCoffeeShopCommandValidatorTests()
        {
            _validator = new UpdateCoffeeShopCommandValidator();
        }

        [Fact]
        public void ShouldHaveValidationError_WhenIdIsEmpty()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto() { Id = Guid.Empty };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(d => d.Id)
                .WithErrorMessage("Coffee shop ID is required.");
        }

        [Fact]
        public void ShouldHaveValidationError_WhenNameExceedsMaxLength()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto { Id = Guid.NewGuid(), Name = new string('A', 101) };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(d => d.Name)
                .WithErrorMessage("The Name field must not exceed 100 characters.");
        }

        [Fact]
        public void ShouldHaveValidationError_WhenAddressExceedsMaxLength()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto() { Id = Guid.NewGuid(), Address = new string('A', 201) };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(d => d.Address)
                .WithErrorMessage("The Address field must not exceed 200 characters.");
        }

        [Fact]
        public void ShouldHaveValidationError_WhenOpeningTimeIsAfterClosingTime()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto
            {
                Id = Guid.NewGuid(),
                OpeningTime = TimeSpan.FromHours(10),
                ClosingTime = TimeSpan.FromHours(9)
            };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(d => d.OpeningTime)
                .WithErrorMessage("Opening time must be earlier than closing time.");
        }

        [Fact]
        public void ShouldHaveValidationError_WhenRatingIsOutOfRange()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto { Id = Guid.NewGuid(), Rating = 6 };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(d => d.Rating)
                .WithErrorMessage("The Rating must be between 0 and 5.");
        }

        [Fact]
        public void ShouldNotHaveValidationError_WhenDtoIsValid()
        {
            // Arrange
            var dto = new CoffeeShopDetailsDto
            {
                Id = Guid.NewGuid(),
                Name = "Valid Name",
                Address = "Valid Address",
                OpeningTime = TimeSpan.FromHours(9),
                ClosingTime = TimeSpan.FromHours(18),
                Rating = 4.5
            };

            // Act & Assert
            var result = _validator.TestValidate(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}