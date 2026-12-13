using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.Common;
using CafeLatte.Domain.Interfaces;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Handlers;

/// <summary>
/// Handles the DeleteCoffeeShopCommand to delete a coffee shop.
/// </summary>
public class DeleteCoffeeShopCommandHandler : IRequestHandler<DeleteCoffeeShopCommand, CommandResponse<bool>>
{
    private readonly ICoffeeShopRepository _repository;

    public DeleteCoffeeShopCommandHandler(ICoffeeShopRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Handles the DeleteCoffeeShopCommand to delete a coffee shop.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<CommandResponse<bool>> Handle(DeleteCoffeeShopCommand command, CancellationToken cancellationToken)
    {
        var coffeeShop = await _repository.GetByIdAsync(command.Id);
        if (coffeeShop == null)
        {
            return CommandResponse<bool>.Failure($"Coffee shop with ID {command.Id} does not exist.");
        }

        await _repository.DeleteAsync(command.Id);
        return CommandResponse<bool>.Success(true, "Coffee shop deleted successfully.");
    }
}