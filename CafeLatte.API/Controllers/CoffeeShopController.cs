using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeLatte.API.Controllers;

/// <summary>
/// Controller for managing coffee shops.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class CoffeeShopsController : ControllerBase
{
    private readonly ICoffeeShopService _coffeeShopService;

    /// <summary>
    /// Initializes a new instance of the <see cref="CoffeeShopsController"/> class.
    /// </summary>
    /// <param name="coffeeShopService">The service handling coffee shop operations.</param>
    public CoffeeShopsController(ICoffeeShopService coffeeShopService)
    {
        _coffeeShopService = coffeeShopService ?? throw new ArgumentNullException(nameof(coffeeShopService));
    }

    /// <summary>
    /// Retrieves all coffee shops with optional filters.
    /// </summary>
    /// <param name="isOpen">Filter by whether the coffee shop is currently open.</param>
    /// <param name="minRating">Filter by minimum rating.</param>
    /// <returns>A list of coffee shops or no content.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAll([FromQuery] bool? isOpen = null, [FromQuery] double? minRating = null)
    {
        var coffeeShops = await _coffeeShopService.GetAllAsync(isOpen, minRating);

        return coffeeShops.Any() 
            ? Ok(coffeeShops) 
            : NoContent();
    }

    /// <summary>
    /// Retrieves a coffee shop by its ID.
    /// </summary>
    /// <param name="id">The ID of the coffee shop.</param>
    /// <returns>The coffee shop details.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var coffeeShop = await _coffeeShopService.GetByIdAsync(id);
        return Ok(coffeeShop);
    }

    /// <summary>
    /// Creates a new coffee shop.
    /// </summary>
    /// <param name="createDto">The DTO containing coffee shop details.</param>
    /// <returns>The created coffee shop.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCoffeeShopDto createDto)
    {
        var createdCoffeeShop = await _coffeeShopService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = createdCoffeeShop.Id }, createdCoffeeShop);
    }

    /// <summary>
    /// Updates an existing coffee shop.
    /// </summary>
    /// <param name="updateDto">The DTO containing updated coffee shop details.</param>
    /// <returns>The updated coffee shop.</returns>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromBody] CoffeeShopDetailsDto updateDto)
    {
        var response = await _coffeeShopService.UpdateAsync(updateDto);

        return response.IsSuccess 
            ? Ok(response.Data) 
            : NotFound(new { Error = response.Message });
    }

    /// <summary>
    /// Deletes a coffee shop by its ID.
    /// </summary>
    /// <param name="deleteDto">The DTO containing the ID of the coffee shop to delete.</param>
    /// <returns>No content if deleted successfully.</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromBody] CoffeeShopDetailsDto deleteDto)
    {
        var response = await _coffeeShopService.DeleteAsync(deleteDto);

        return response.IsSuccess 
            ? NoContent() 
            : NotFound(new { Error = response.Message });
    }
}