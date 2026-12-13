using AutoMapper;
using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Handlers;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using Moq;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Handlers
{
    public class CreateCoffeeShopCommandHandlerTests
    {
        private readonly Mock<ICoffeeShopRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;

        public CreateCoffeeShopCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICoffeeShopRepository>();
            _mapperMock = new Mock<IMapper>();
        }

        [Fact]
        public async Task Handle_ShouldReturnCreatedCoffeeShopDetails()
        {
            // Arrange
            var handler = new CreateCoffeeShopCommandHandler(_repositoryMock.Object, _mapperMock.Object);
            var command = new CreateCoffeeShopCommand(new CreateCoffeeShopDto { Name = "Test Cafe", Rating = 4.5 });
            var coffeeShop = new CoffeeShop(Guid.NewGuid(), "Test Cafe", "123 Street", TimeSpan.Zero, TimeSpan.FromHours(8));
            _mapperMock.Setup(m => m.Map<CoffeeShop>(command)).Returns(coffeeShop);
            _mapperMock.Setup(m => m.Map<CoffeeShopDetailsDto>(coffeeShop)).Returns(new CoffeeShopDetailsDto { Name = "Test Cafe" });

            // Act
            var result = await handler.Handle(command, default);

            // Assert
            Assert.Equal("Test Cafe", result.Name);
        }
    }
}