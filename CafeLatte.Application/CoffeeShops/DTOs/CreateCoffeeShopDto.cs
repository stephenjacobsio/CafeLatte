using System.ComponentModel.DataAnnotations;

namespace CafeLatte.Application.CoffeeShops.DTOs;

/// <summary>
/// Data Transfer Object for creating a new CoffeeShop.
/// </summary>
public class CreateCoffeeShopDto
{
    /// <summary>
    /// Gets or sets the name of the coffee shop.
    /// </summary>
    [Required(ErrorMessage = "The Name field is required.")]
    [StringLength(100, ErrorMessage = "The Name field must not exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address of the coffee shop.
    /// </summary>
    [Required(ErrorMessage = "The Address field is required.")]
    [StringLength(200, ErrorMessage = "The Address field must not exceed 200 characters.")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the opening time of the coffee shop.
    /// </summary>
    [Required(ErrorMessage = "The Opening Time field is required.")]
    public TimeSpan OpeningTime { get; set; }

    /// <summary>
    /// Gets or sets the closing time of the coffee shop.
    /// </summary>
    [Required(ErrorMessage = "The Closing Time field is required.")]
    public TimeSpan ClosingTime { get; set; }

    /// <summary>
    /// Gets or sets the optional location details of the coffee shop.
    /// </summary>
    [StringLength(200, ErrorMessage = "The Location field must not exceed 200 characters.")]
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the rating of the coffee shop (0 to 5).
    /// </summary>
    [Range(0, 5, ErrorMessage = "The Rating must be between 0 and 5.")]
    public double Rating { get; set; }
}