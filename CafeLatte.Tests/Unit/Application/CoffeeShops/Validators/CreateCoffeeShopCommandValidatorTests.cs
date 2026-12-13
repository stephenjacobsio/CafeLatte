using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Validators;
using FluentValidation.TestHelper;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Validators
{
    public class CreateCoffeeShopCommandValidatorTests
    {
        private readonly CreateCoffeeShopCommandValidator _validator;

        public CreateCoffeeShopCommandValidatorTests()
        {
            _validator = new CreateCoffeeShopCommandValidator();
        }

        [Fact]
        public void ShouldHaveValidationError_WhenNameIsEmpty()
        {
            // Arrange
            var command = new CreateCoffeeShopCommand(new CreateCoffeeShopDto { Name = string.Empty });

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.CoffeeShopDto.Name);
        }
    }
}