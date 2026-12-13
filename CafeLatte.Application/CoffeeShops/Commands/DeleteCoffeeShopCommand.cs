using CafeLatte.Application.Common;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Commands;

/// <summary>
/// Command to delete a coffee shop by its ID.
/// </summary>
public class DeleteCoffeeShopCommand : IRequest<CommandResponse<bool>>
{
    /// <summary>
    /// Gets the ID of the coffee shop to delete.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteCoffeeShopCommand"/> class.
    /// </summary>
    /// <param name="id">The ID of the coffee shop to delete.</param>
    public DeleteCoffeeShopCommand(Guid id)
    {
        Id = id != Guid.Empty ? id : throw new ArgumentException("ID cannot be an empty GUID.", nameof(id));
    }
}