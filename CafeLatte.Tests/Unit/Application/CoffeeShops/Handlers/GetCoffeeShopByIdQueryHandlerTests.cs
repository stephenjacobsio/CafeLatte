using AutoMapper;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Handlers;
using CafeLatte.Application.CoffeeShops.Queries;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using Moq;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Handlers;

public class GetCoffeeShopByIdQueryHandlerTests
{
    private readonly Mock<ICoffeeShopRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetCoffeeShopByIdQueryHandler _handler;

    public GetCoffeeShopByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<ICoffeeShopRepository>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetCoffeeShopByIdQueryHandler(_repositoryMock.Object, _mapperMock.Object);
    }
    
    [Fact]
    public async Task Handle_Should_ReturnCoffeeShopDetailsDto_When_CoffeeShopExists()
    {
        // Arrange
        var handler = new GetCoffeeShopByIdQueryHandler(_repositoryMock.Object, _mapperMock.Object);
        var coffeeShop = new CoffeeShop(Guid.NewGuid(), "Test Cafe", "123 Test Address", TimeSpan.FromHours(8), TimeSpan.FromHours(22), "Test Location", 4.5);
        var expectedDto = new CoffeeShopDetailsDto
        {
            Id = coffeeShop.Id,
            Name = coffeeShop.Name,
            Address = coffeeShop.Address,
            OpeningTime = coffeeShop.OpeningTime,
            ClosingTime = coffeeShop.ClosingTime,
            Location = coffeeShop.Location,
            Rating = coffeeShop.Rating ?? 0
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(coffeeShop.Id)).ReturnsAsync(coffeeShop);
        _mapperMock.Setup(m => m.Map<CoffeeShopDetailsDto>(coffeeShop)).Returns(expectedDto);

        // Act
        var response = await handler.Handle(new GetCoffeeShopByIdQuery(coffeeShop.Id), default);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(expectedDto, response);
    }

    [Fact]
    public async Task Handle_Should_ReturnNull_When_CoffeeShopDoesNotExist()
    {
        // Arrange
        var query = new GetCoffeeShopByIdQuery(Guid.NewGuid());

        _repositoryMock.Setup(r => r.GetByIdAsync(query.Id)).ReturnsAsync((CoffeeShop?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}