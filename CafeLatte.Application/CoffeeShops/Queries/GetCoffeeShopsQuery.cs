using CafeLatte.Application.CoffeeShops.DTOs;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Queries;

/// <summary>
/// Query to retrieve coffee shops with optional filters for open status and minimum rating.
/// </summary>
public class GetCoffeeShopsQuery : IRequest<IEnumerable<CoffeeShopDetailsDto>>
{
    /// <summary>
    /// Gets a value indicating whether to filter by open status.
    /// </summary>
    public bool? IsOpen { get; }

    /// <summary>
    /// Gets the minimum rating to filter by.
    /// </summary>
    public double? MinRating { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GetCoffeeShopsQuery"/> class.
    /// </summary>
    /// <param name="isOpen">Optional filter for open status. Null indicates no filter.</param>
    /// <param name="minRating">Optional filter for minimum rating. Null indicates no filter.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="minRating"/> is less than 0 or greater than 5.
    /// </exception>
    public GetCoffeeShopsQuery(bool? isOpen = null, double? minRating = null)
    {
        if (minRating is < 0 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(minRating), "Minimum rating must be between 0 and 5.");
        }

        IsOpen = isOpen;
        MinRating = minRating;
    }
}