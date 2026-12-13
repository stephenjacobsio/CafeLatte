using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.Common;

namespace CafeLatte.Application.CoffeeShops.Services;

/// <summary>
/// Interface for managing coffee shop operations.
/// </summary>
public interface ICoffeeShopService
{
    /// <summary>
    /// Retrieves all coffee shops with optional filters.
    /// </summary>
    /// <param name="isOpen">Optional filter to retrieve only open coffee shops.</param>
    /// <param name="minRating">Optional filter to retrieve coffee shops with a minimum rating.</param>
    /// <returns>A list of coffee shop details.</returns>
    Task<IEnumerable<CoffeeShopDetailsDto>> GetAllAsync(bool? isOpen, double? minRating);

    /// <summary>
    /// Retrieves a coffee shop by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop.</param>
    /// <returns>The coffee shop details.</returns>
    Task<CoffeeShopDetailsDto> GetByIdAsync(Guid id);

    /// <summary>
    /// Creates a new coffee shop.
    /// </summary>
    /// <param name="dto">The details of the coffee shop to create.</param>
    /// <returns>The details of the created coffee shop.</returns>
    Task<CoffeeShopDetailsDto> CreateAsync(CreateCoffeeShopDto dto);

    /// <summary>
    /// Updates an existing coffee shop.
    /// </summary>
    /// <param name="dto">The details of the coffee shop to update.</param>
    /// <returns>A response indicating the success of the operation and the updated coffee shop details.</returns>
    Task<CommandResponse<CoffeeShopDetailsDto>> UpdateAsync(CoffeeShopDetailsDto dto);

    /// <summary>
    /// Deletes a coffee shop by its unique identifier.
    /// </summary>
    /// <param name="dto">The details of the coffee shop to delete.</param>
    /// <returns>A response indicating the success of the operation.</returns>
    Task<CommandResponse<bool>> DeleteAsync(CoffeeShopDetailsDto dto);
}