using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Validators
{
    public class DeleteCoffeeShopCommandValidatorTests
    {
        private readonly DeleteCoffeeShopCommandValidator _validator;

        public DeleteCoffeeShopCommandValidatorTests()
        {
            _validator = new DeleteCoffeeShopCommandValidator();
        }

        [Fact]
        public void ShouldHaveValidationError_WhenIdIsEmpty()
        {
            // Arrange
            var validator = new DeleteCoffeeShopCommandValidator();
            var command = new DeleteCoffeeShopCommand(Guid.NewGuid()) { Id = Guid.Empty }; // Manually set the ID to empty

            // Act & Assert
            var result = validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Id)
                .WithErrorMessage("The Coffee Shop ID must not be empty.");
        }

        [Fact]
        public void ShouldNotHaveValidationError_WhenIdIsValid()
        {
            // Arrange
            var command = new DeleteCoffeeShopCommand(Guid.NewGuid());

            // Act & Assert
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(c => c.Id);
        }
    }
}