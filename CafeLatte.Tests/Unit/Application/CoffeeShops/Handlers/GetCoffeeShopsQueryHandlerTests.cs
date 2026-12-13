using AutoMapper;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Handlers;
using CafeLatte.Application.CoffeeShops.Queries;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using Moq;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Handlers
{
    public class GetCoffeeShopsQueryHandlerTests
    {
        private readonly Mock<ICoffeeShopRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;

        public GetCoffeeShopsQueryHandlerTests()
        {
            _repositoryMock = new Mock<ICoffeeShopRepository>();
            _mapperMock = new Mock<IMapper>();
        }

        [Fact]
        public async Task Handle_ShouldReturnFilteredCoffeeShops()
        {
            // Arrange
            var handler = new GetCoffeeShopsQueryHandler(_repositoryMock.Object, _mapperMock.Object);
            var query = new GetCoffeeShopsQuery(isOpen: true, minRating: 4.0);

            var coffeeShops = new List<CoffeeShop>
            {
                new(Guid.NewGuid(), "Cafe 1", "123 Street", TimeSpan.Zero, TimeSpan.FromHours(8), rating: 4.5),
                new(Guid.NewGuid(), "Cafe 2", "456 Street", TimeSpan.Zero, TimeSpan.FromHours(8), rating: 3.0)
            };

            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(coffeeShops);

            var mappedShops = coffeeShops.Where(cs => cs.Rating >= 4.0)
                .Select(cs => new CoffeeShopDetailsDto { Name = cs.Name, Rating = cs.Rating })
                .ToList();

            _mapperMock.Setup(m => m.Map<IEnumerable<CoffeeShopDetailsDto>>(It.IsAny<IEnumerable<CoffeeShop>>()))
                .Returns(mappedShops);

            // Act
            var result = await handler.Handle(query, default);

            // Assert
            Assert.Single(result);
            Assert.Equal("Cafe 1", result.First().Name);
        }
    }
}