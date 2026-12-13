using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.Common;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Commands;

/// <summary>
/// Command to update an existing coffee shop.
/// </summary>
public class UpdateCoffeeShopCommand : IRequest<CommandResponse<CoffeeShopDetailsDto>>
{
    /// <summary>
    /// Gets the DTO containing updated coffee shop details.
    /// </summary>
    public CoffeeShopDetailsDto CoffeeShopDto { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCoffeeShopCommand"/> class.
    /// </summary>
    /// <param name="dto">The DTO containing updated coffee shop details.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="dto"/> is null.</exception>
    public UpdateCoffeeShopCommand(CoffeeShopDetailsDto dto)
    {
        CoffeeShopDto = dto ?? throw new ArgumentNullException(nameof(dto));
    }
}