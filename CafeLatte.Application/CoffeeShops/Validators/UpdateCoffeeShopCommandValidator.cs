using CafeLatte.Application.CoffeeShops.DTOs;
using FluentValidation;

namespace CafeLatte.Application.CoffeeShops.Validators;

/// <summary>
/// Validator for the UpdateCoffeeShopCommand.
/// </summary>
public class UpdateCoffeeShopCommandValidator : AbstractValidator<CoffeeShopDetailsDto>
{
    public UpdateCoffeeShopCommandValidator()
    {
        RuleFor(dto => dto.Id)
            .NotEmpty()
            .WithMessage("Coffee shop ID is required.");

        RuleFor(dto => dto.Name)
            .MaximumLength(100)
            .WithMessage("The Name field must not exceed 100 characters.");

        RuleFor(dto => dto.Address)
            .MaximumLength(200)
            .WithMessage("The Address field must not exceed 200 characters.");

        RuleFor(dto => dto.Rating)
            .InclusiveBetween(0, 5)
            .WithMessage("The Rating must be between 0 and 5.");
        
        RuleFor(dto => dto.OpeningTime)
            .LessThan(dto => dto.ClosingTime)
            .WithMessage("Opening time must be earlier than closing time.");
    }
}