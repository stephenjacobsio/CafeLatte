using AutoMapper;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Queries;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Handlers;

/// <summary>
/// Handles the GetCoffeeShopsQuery to retrieve all coffee shops.
/// </summary>
public class GetCoffeeShopsQueryHandler : IRequestHandler<GetCoffeeShopsQuery, IEnumerable<CoffeeShopDetailsDto>>
{
    private readonly ICoffeeShopRepository _repository;
    private readonly IMapper _mapper;

    public GetCoffeeShopsQueryHandler(ICoffeeShopRepository repository, IMapper mapper)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Handles the GetCoffeeShopsQuery to retrieve all coffee shops.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<IEnumerable<CoffeeShopDetailsDto>> Handle(GetCoffeeShopsQuery request, CancellationToken cancellationToken)
    {
        var coffeeShops = await _repository.GetAllAsync();

        var filteredShops = FilterCoffeeShops(coffeeShops, request.IsOpen, request.MinRating);

        return _mapper.Map<IEnumerable<CoffeeShopDetailsDto>>(filteredShops);
    }

    /// <summary>
    /// Filters coffee shops based on the query parameters.
    /// </summary>
    /// <param name="shops"></param>
    /// <param name="isOpen"></param>
    /// <param name="minRating"></param>
    /// <returns></returns>
    private static IEnumerable<CoffeeShop> FilterCoffeeShops(IEnumerable<CoffeeShop> shops, bool? isOpen, double? minRating)
    {
        return shops.Where(cs =>
            (!isOpen.HasValue || (isOpen.Value
                ? DateTime.Now.TimeOfDay >= cs.OpeningTime && DateTime.Now.TimeOfDay <= cs.ClosingTime
                : DateTime.Now.TimeOfDay < cs.OpeningTime || DateTime.Now.TimeOfDay > cs.ClosingTime)) &&
            (!minRating.HasValue || cs.Rating >= minRating.Value));
    }
}