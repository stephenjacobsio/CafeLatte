using CafeLatte.Application.CoffeeShops.Commands;
using FluentValidation;

namespace CafeLatte.Application.CoffeeShops.Validators;

public class DeleteCoffeeShopCommandValidator : AbstractValidator<DeleteCoffeeShopCommand>
{
    public DeleteCoffeeShopCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty()
            .WithMessage("The Coffee Shop ID must not be empty.");
    }
}