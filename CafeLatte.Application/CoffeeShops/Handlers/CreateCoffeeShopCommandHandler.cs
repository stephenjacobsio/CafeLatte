using AutoMapper;
using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Handlers;
/// <summary>
/// Handler for the CreateCoffeeShopCommand.
/// </summary>
public class CreateCoffeeShopCommandHandler : IRequestHandler<CreateCoffeeShopCommand, CoffeeShopDetailsDto>
{
    private readonly ICoffeeShopRepository _repository;
    private readonly IMapper _mapper;

    public CreateCoffeeShopCommandHandler(ICoffeeShopRepository repository, IMapper mapper)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Handles the CreateCoffeeShopCommand to create a new coffee shop.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<CoffeeShopDetailsDto> Handle(CreateCoffeeShopCommand command, CancellationToken cancellationToken)
    {
        // Validation is handled separately by FluentValidation
        var coffeeShop = _mapper.Map<CoffeeShop>(command);

        await _repository.AddAsync(coffeeShop);
        return _mapper.Map<CoffeeShopDetailsDto>(coffeeShop);
    }
}