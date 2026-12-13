using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using CafeLatte.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CafeLatte.Infrastructure.Repositories;

/// <summary>
/// Repository for managing coffee shop entities.
/// </summary>
public class CoffeeShopRepository : ICoffeeShopRepository
{
    private readonly CoffeeShopContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CoffeeShopRepository"/> class.
    /// </summary>
    /// <param name="context"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public CoffeeShopRepository(CoffeeShopContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Add a new coffee shop to the database.
    /// </summary>
    /// <param name="coffeeShop"></param>
    public async Task AddAsync(CoffeeShop coffeeShop)
    {
        await _context.CoffeeShops.AddAsync(coffeeShop);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Get a coffee shop by its unique identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<CoffeeShop?> GetByIdAsync(Guid id)
    {
        return await _context.CoffeeShops.FindAsync(id);
    }

    /// <summary>
    /// Get all coffee shops from the database.
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<CoffeeShop>> GetAllAsync()
    {
        return await _context.CoffeeShops.ToListAsync();
    }

    // TODO: Break this method into smaller methods
    /// <summary>
    /// Get coffee shops from the database based on filters.
    /// </summary>
    /// <param name="isOpen"></param>
    /// <param name="minRating"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<IEnumerable<CoffeeShop>> GetFilteredAsync(
        bool? isOpen = null, 
        double? minRating = null, 
        int? pageIndex = null, 
        int? pageSize = null)
    {
        // Base query
        var query = _context.CoffeeShops.AsQueryable();

        // Apply filters
        if (isOpen.HasValue)
        {
            var currentTime = DateTime.Now.TimeOfDay;
            query = isOpen.Value
                ? query.Where(cs => currentTime >= cs.OpeningTime && currentTime <= cs.ClosingTime)
                : query.Where(cs => currentTime < cs.OpeningTime || currentTime > cs.ClosingTime);
        }

        if (minRating.HasValue)
        {
            query = query.Where(cs => cs.Rating >= minRating.Value);
        }

        // TODO: Implement paging
        if (pageIndex.HasValue && pageSize.HasValue)
        {
            query = query
                .Skip(pageIndex.Value * pageSize.Value)
                .Take(pageSize.Value);
        }

        // Execute the query and return results
        return await query.ToListAsync();
    }

    /// <summary>
    /// Update an existing coffee shop in the database.
    /// </summary>
    /// <param name="coffeeShop"></param>
    public async Task UpdateAsync(CoffeeShop coffeeShop)
    {
        _context.CoffeeShops.Update(coffeeShop);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Delete a coffee shop from the database.
    /// </summary>
    /// <param name="id"></param>
    public async Task DeleteAsync(Guid id)
    {
        var coffeeShop = await _context.CoffeeShops.FindAsync(id);
        if (coffeeShop == null) return;

        _context.CoffeeShops.Remove(coffeeShop);
        await _context.SaveChangesAsync();
    }
}