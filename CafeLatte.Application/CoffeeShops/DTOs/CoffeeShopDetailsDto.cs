namespace CafeLatte.Application.CoffeeShops.DTOs;

/// <summary>
/// Data Transfer Object for detailed CoffeeShop information.
/// </summary>
public class CoffeeShopDetailsDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the coffee shop.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the coffee shop.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address of the coffee shop.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the opening time of the coffee shop.
    /// </summary>
    public TimeSpan OpeningTime { get; set; }

    /// <summary>
    /// Gets or sets the closing time of the coffee shop.
    /// </summary>
    public TimeSpan ClosingTime { get; set; }

    /// <summary>
    /// Gets or sets the optional location details of the coffee shop.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the rating of the coffee shop (0 to 5).
    /// </summary>
    public double? Rating { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the coffee shop is currently open.
    /// </summary>
    public bool IsOpen => DateTime.Now.TimeOfDay >= OpeningTime && DateTime.Now.TimeOfDay <= ClosingTime;
}