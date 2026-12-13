using AutoMapper;
using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.Common;
using CafeLatte.Domain.Interfaces;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Handlers;

/// <summary>
/// Handler for updating a coffee shop.
/// </summary>
public class UpdateCoffeeShopCommandHandler : IRequestHandler<UpdateCoffeeShopCommand, CommandResponse<CoffeeShopDetailsDto>>
{
    private readonly ICoffeeShopRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCoffeeShopCommandHandler(ICoffeeShopRepository repository, IMapper mapper)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Handles the UpdateCoffeeShopCommand to update an existing coffee shop.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<CommandResponse<CoffeeShopDetailsDto>> Handle(UpdateCoffeeShopCommand command, CancellationToken cancellationToken)
    {
        var coffeeShop = await _repository.GetByIdAsync(command.CoffeeShopDto.Id);
        if (coffeeShop == null)
        {
            return new CommandResponse<CoffeeShopDetailsDto>($"Coffee shop with ID {command.CoffeeShopDto.Id} does not exist.");
        }

        _mapper.Map(command.CoffeeShopDto, coffeeShop);
        await _repository.UpdateAsync(coffeeShop);

        var mappedDto = _mapper.Map<CoffeeShopDetailsDto>(coffeeShop);
        if (mappedDto == null)
        {
            throw new InvalidOperationException("Mapping failed; resulting DTO is null.");
        }

        return new CommandResponse<CoffeeShopDetailsDto>(mappedDto);
    }
}