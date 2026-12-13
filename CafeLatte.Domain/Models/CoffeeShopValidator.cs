using CafeLatte.Domain.Exceptions;

namespace CafeLatte.Domain.Models;

/// <summary>
/// Provides validation methods for coffee shop properties.
/// </summary>
public static class CoffeeShopValidator
{
    /// <summary>
    /// Validates the properties of a coffee shop.
    /// </summary>
    /// <param name="name">The name of the coffee shop.</param>
    /// <param name="address">The address of the coffee shop.</param>
    /// <param name="openingTime">The opening time of the coffee shop.</param>
    /// <param name="closingTime">The closing time of the coffee shop.</param>
    /// <param name="rating">The optional rating of the coffee shop.</param>
    /// <exception cref="InvalidCoffeeShopException">Thrown when validation fails.</exception>
    public static void Validate(
        string name,
        string address,
        TimeSpan openingTime,
        TimeSpan closingTime,
        double? rating)
    {
        ValidateName(name);
        ValidateAddress(address);
        ValidateHours(openingTime, closingTime);
        ValidateRating(rating);
    }

    /// <summary>
    /// Validates the name of the coffee shop.
    /// </summary>
    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidCoffeeShopException("Name is required.");
        }
    }

    /// <summary>
    /// Validates the address of the coffee shop.
    /// </summary>
    private static void ValidateAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidCoffeeShopException("Address is required.");
        }
    }

    /// <summary>
    /// Validates the opening and closing times of the coffee shop.
    /// </summary>
    private static void ValidateHours(TimeSpan openingTime, TimeSpan closingTime)
    {
        if (openingTime >= closingTime)
        {
            throw new InvalidCoffeeShopException("Opening time must be before closing time.");
        }
    }

    /// <summary>
    /// Validates the rating of the coffee shop.
    /// </summary>
    private static void ValidateRating(double? rating)
    {
        if (rating is < 0 or > 5)
        {
            throw new InvalidCoffeeShopException("Rating must be between 0 and 5.");
        }
    }
}