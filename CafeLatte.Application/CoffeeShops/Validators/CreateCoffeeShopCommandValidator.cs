using CafeLatte.Application.CoffeeShops.Commands;
using FluentValidation;

namespace CafeLatte.Application.CoffeeShops.Validators;

public class CreateCoffeeShopCommandValidator : AbstractValidator<CreateCoffeeShopCommand>
{
    public CreateCoffeeShopCommandValidator()
    {
        RuleFor(command => command.CoffeeShopDto.Name)
            .NotEmpty()
            .WithMessage("The Name field is required.")
            .MaximumLength(100)
            .WithMessage("The Name field must not exceed 100 characters.");

        RuleFor(command => command.CoffeeShopDto.Address)
            .NotEmpty()
            .WithMessage("The Address field is required.")
            .MaximumLength(200)
            .WithMessage("The Address field must not exceed 200 characters.");

        RuleFor(command => command.CoffeeShopDto.OpeningTime)
            .LessThan(command => command.CoffeeShopDto.ClosingTime)
            .WithMessage("Opening time must be earlier than closing time.")
            .When(command => command.CoffeeShopDto.OpeningTime != TimeSpan.Zero && command.CoffeeShopDto.ClosingTime != TimeSpan.Zero);

        RuleFor(command => command.CoffeeShopDto.Rating)
            .InclusiveBetween(0, 5)
            .WithMessage("The Rating must be between 0 and 5.");
    }
}