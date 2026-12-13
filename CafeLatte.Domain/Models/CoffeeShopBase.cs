namespace CafeLatte.Domain.Models;

/// <summary>
/// Base class for coffee shop entities.
/// </summary>
public abstract class CoffeeShopBase
{
    /// <summary>
    /// Gets the unique identifier of the coffee shop.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the name of the coffee shop.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Gets the address of the coffee shop.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// Gets the opening time of the coffee shop.
    /// </summary>
    public TimeSpan OpeningTime { get; init; }

    /// <summary>
    /// Gets the closing time of the coffee shop.
    /// </summary>
    public TimeSpan ClosingTime { get; init; }

    /// <summary>
    /// Gets the optional location details of the coffee shop.
    /// </summary>
    public string? Location { get; init; }

    /// <summary>
    /// Gets the optional rating of the coffee shop.
    /// </summary>
    public double? Rating { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CoffeeShopBase"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop.</param>
    /// <param name="name">The name of the coffee shop.</param>
    /// <param name="address">The address of the coffee shop.</param>
    /// <param name="openingTime">The opening time of the coffee shop.</param>
    /// <param name="closingTime">The closing time of the coffee shop.</param>
    /// <param name="location">The optional location details of the coffee shop.</param>
    /// <param name="rating">The optional rating of the coffee shop.</param>
    /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
    protected CoffeeShopBase(
        Guid id,
        string name,
        string address,
        TimeSpan openingTime,
        TimeSpan closingTime,
        string? location = null,
        double? rating = null)
    {
        // Validate using external validation class
        CoffeeShopValidator.Validate(name, address, openingTime, closingTime, rating);

        Id = id;
        Name = name;
        Address = address;
        OpeningTime = openingTime;
        ClosingTime = closingTime;
        Location = location;
        Rating = rating;
    }

    /// <summary>
    /// Determines whether the coffee shop is currently open based on the provided time.
    /// </summary>
    /// <param name="currentTime">The time to check.</param>
    /// <returns>True if the coffee shop is open; otherwise, false.</returns>
    public bool IsOpen(TimeSpan currentTime)
    {
        return currentTime >= OpeningTime && currentTime <= ClosingTime;
    }
}