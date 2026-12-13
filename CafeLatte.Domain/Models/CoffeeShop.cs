namespace CafeLatte.Domain.Models;

/// <summary>
/// Represents a specific coffee shop entity.
/// </summary>
public class CoffeeShop : CoffeeShopBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CoffeeShop"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop.</param>
    /// <param name="name">The name of the coffee shop.</param>
    /// <param name="address">The address of the coffee shop.</param>
    /// <param name="openingTime">The opening time of the coffee shop.</param>
    /// <param name="closingTime">The closing time of the coffee shop.</param>
    /// <param name="location">The optional location details of the coffee shop.</param>
    /// <param name="rating">The optional rating of the coffee shop.</param>
    public CoffeeShop(
        Guid id,
        string name,
        string address,
        TimeSpan openingTime,
        TimeSpan closingTime,
        string? location = null,
        double? rating = null)
        : base(id, name, address, openingTime, closingTime, location, rating)
    {
    }
}