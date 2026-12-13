using CafeLatte.Domain.Models;

namespace CafeLatte.Domain.Interfaces;

/// <summary>
/// Repository interface for managing coffee shop entities.
/// </summary>
public interface ICoffeeShopRepository
{
    /// <summary>
    /// Adds a new coffee shop to the repository.
    /// </summary>
    /// <param name="coffeeShop">The coffee shop entity to add.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddAsync(CoffeeShop coffeeShop);

    /// <summary>
    /// Retrieves a coffee shop by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop.</param>
    /// <returns>
    /// A task representing the asynchronous operation. 
    /// The task result contains the coffee shop entity, or null if not found.
    /// </returns>
    Task<CoffeeShop?> GetByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all coffee shops.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation. 
    /// The task result contains a collection of all coffee shop entities.
    /// </returns>
    Task<IEnumerable<CoffeeShop>> GetAllAsync();

    /// <summary>
    /// Retrieves coffee shops with optional filters and pagination.
    /// </summary>
    /// <param name="isOpen">Filter by open status (optional).</param>
    /// <param name="minRating">Filter by minimum rating (optional).</param>
    /// <param name="pageIndex">The zero-based index of the page (optional).</param>
    /// <param name="pageSize">The size of the page (optional).</param>
    /// <returns>
    /// A task representing the asynchronous operation. 
    /// The task result contains a collection of filtered and paginated coffee shop entities.
    /// </returns>
    Task<IEnumerable<CoffeeShop>> GetFilteredAsync(
        bool? isOpen = null, 
        double? minRating = null, 
        int? pageIndex = null, 
        int? pageSize = null);

    /// <summary>
    /// Updates an existing coffee shop.
    /// </summary>
    /// <param name="coffeeShop">The coffee shop entity to update.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(CoffeeShop coffeeShop);

    /// <summary>
    /// Deletes a coffee shop by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the coffee shop to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteAsync(Guid id);
}