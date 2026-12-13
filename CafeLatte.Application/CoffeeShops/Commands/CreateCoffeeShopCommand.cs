using CafeLatte.Application.CoffeeShops.DTOs;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Commands;

/// <summary>
/// Command for creating a new coffee shop.
/// </summary>
public class CreateCoffeeShopCommand : IRequest<CoffeeShopDetailsDto>
{
    /// <summary>
    /// Gets the details of the coffee shop to create.
    /// </summary>
    public CreateCoffeeShopDto CoffeeShopDto { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCoffeeShopCommand"/> class.
    /// </summary>
    /// <param name="coffeeShopDto">The DTO containing coffee shop details.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="coffeeShopDto"/> is null.</exception>
    public CreateCoffeeShopCommand(CreateCoffeeShopDto coffeeShopDto)
    {
        CoffeeShopDto = coffeeShopDto ?? throw new ArgumentNullException(nameof(coffeeShopDto), "Coffee shop DTO cannot be null.");
    }
}