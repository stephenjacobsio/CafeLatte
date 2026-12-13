using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Queries;
using CafeLatte.Application.Common;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Services;

/// <summary>
/// Service class for managing coffee shops.
/// </summary>
public class CoffeeShopService : ICoffeeShopService
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="CoffeeShopService"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling queries and commands.</param>
    public CoffeeShopService(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    /// <summary>
    /// Retrieves all coffee shops with optional filters.
    /// </summary>
    /// <param name="isOpen">Filter by open status.</param>
    /// <param name="minRating">Filter by minimum rating.</param>
    /// <returns>List of coffee shop details DTOs.</returns>
    public async Task<IEnumerable<CoffeeShopDetailsDto>> GetAllAsync(bool? isOpen, double? minRating)
    {
        var query = new GetCoffeeShopsQuery(isOpen, minRating);
        return await _mediator.Send(query);
    }

    /// <summary>
    /// Retrieves a coffee shop by its ID.
    /// </summary>
    /// <param name="id">The coffee shop ID.</param>
    /// <returns>Details of the coffee shop.</returns>
    public async Task<CoffeeShopDetailsDto> GetByIdAsync(Guid id)
    {
        var query = new GetCoffeeShopByIdQuery(id);
        return await _mediator.Send(query);
    }

    /// <summary>
    /// Creates a new coffee shop.
    /// </summary>
    /// <param name="dto">The coffee shop creation details.</param>
    /// <returns>The created coffee shop details.</returns>
    public async Task<CoffeeShopDetailsDto> CreateAsync(CreateCoffeeShopDto dto)
    {
        var command = new CreateCoffeeShopCommand(dto);
        return await _mediator.Send(command);
    }

    /// <summary>
    /// Updates an existing coffee shop.
    /// </summary>
    /// <param name="dto">The coffee shop update details.</param>
    /// <returns>The updated coffee shop details wrapped in a command response.</returns>
    public async Task<CommandResponse<CoffeeShopDetailsDto>> UpdateAsync(CoffeeShopDetailsDto dto)
    {
        var command = new UpdateCoffeeShopCommand(dto);
        return await _mediator.Send(command);
    }

    /// <summary>
    /// Deletes a coffee shop by its ID.
    /// </summary>
    /// <param name="dto">The coffee shop delete request.</param>
    /// <returns>A command response indicating success or failure.</returns>
    public async Task<CommandResponse<bool>> DeleteAsync(CoffeeShopDetailsDto dto)
    {
        var command = new DeleteCoffeeShopCommand(dto.Id);
        return await _mediator.Send(command);
    }
}