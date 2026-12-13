using CafeLatte.Application.CoffeeShops.DTOs;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Queries;

/// <summary>
/// Query to retrieve a coffee shop by its unique identifier.
/// </summary>
public class GetCoffeeShopByIdQuery : IRequest<CoffeeShopDetailsDto>
{
    /// <summary>
    /// Gets the unique identifier of the coffee shop.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GetCoffeeShopByIdQuery"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop to retrieve.</param>
    /// <exception cref="ArgumentException">Thrown when the provided <paramref name="id"/> is an empty GUID.</exception>
    public GetCoffeeShopByIdQuery(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The coffee shop ID must not be empty.", nameof(id));
        }

        Id = id;
    }
}