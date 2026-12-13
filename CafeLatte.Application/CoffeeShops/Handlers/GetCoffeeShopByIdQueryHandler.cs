using AutoMapper;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Queries;
using CafeLatte.Domain.Interfaces;
using MediatR;

namespace CafeLatte.Application.CoffeeShops.Handlers
{
    /// <summary>
    /// Handles the GetCoffeeShopByIdQuery to retrieve a coffee shop by ID.
    /// </summary>
    public class GetCoffeeShopByIdQueryHandler : IRequestHandler<GetCoffeeShopByIdQuery, CoffeeShopDetailsDto?>
    {
        private readonly ICoffeeShopRepository _repository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCoffeeShopByIdQueryHandler"/> class.
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="mapper"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public GetCoffeeShopByIdQueryHandler(ICoffeeShopRepository repository, IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <summary>
        /// Handles the GetCoffeeShopByIdQuery to retrieve a coffee shop by ID.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CoffeeShopDetailsDto?> Handle(GetCoffeeShopByIdQuery request, CancellationToken cancellationToken)
        {
            var coffeeShop = await _repository.GetByIdAsync(request.Id);
            
            return coffeeShop == null ? null :
                
                _mapper.Map<CoffeeShopDetailsDto>(coffeeShop);
        }
    }
}