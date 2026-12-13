using CafeLatte.API.Controllers;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CafeLatte.Tests.Unit.API.Controllers
{
    public class CoffeeShopsControllerTests
    {
        private readonly Mock<ICoffeeShopService> _serviceMock;

        public CoffeeShopsControllerTests()
        {
            _serviceMock = new Mock<ICoffeeShopService>();
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenCoffeeShopsExist()
        {
            // Arrange
            var controller = new CoffeeShopsController(_serviceMock.Object);
            var coffeeShops = new List<CoffeeShopDetailsDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Cafe 1" }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(coffeeShops);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedShops = Assert.IsAssignableFrom<IEnumerable<CoffeeShopDetailsDto>>(okResult.Value);
            Assert.Single(returnedShops);
        }
    }
}