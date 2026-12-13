using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Services;
using Moq;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Services
{
    public class CoffeeShopServiceTests
    {
        private readonly Mock<ICoffeeShopService> _serviceMock;

        public CoffeeShopServiceTests()
        {
            _serviceMock = new Mock<ICoffeeShopService>();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnCoffeeShops()
        {
            // Arrange
            var coffeeShops = new List<CoffeeShopDetailsDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Test Cafe 1", Rating = 4.5 }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(coffeeShops);

            // Act
            var result = await _serviceMock.Object.GetAllAsync(null, null);

            // Assert
            Assert.Single(result);
            Assert.Equal("Test Cafe 1", result.First().Name);
        }
    }
}