using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.Handlers;
using CafeLatte.Application.Common;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using Moq;
using Xunit;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Handlers
{
    public class DeleteCoffeeShopCommandHandlerTests
    {
        private readonly Mock<ICoffeeShopRepository> _repositoryMock;

        public DeleteCoffeeShopCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICoffeeShopRepository>();
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResponse_WhenCoffeeShopExists()
        {
            // Arrange
            var handler = new DeleteCoffeeShopCommandHandler(_repositoryMock.Object);
            var coffeeShopId = Guid.NewGuid();
            var command = new DeleteCoffeeShopCommand(coffeeShopId);
            var coffeeShop = new CoffeeShop(coffeeShopId, "Test Cafe", "123 Street", TimeSpan.Zero, TimeSpan.FromHours(8));

            _repositoryMock.Setup(r => r.GetByIdAsync(coffeeShopId)).ReturnsAsync(coffeeShop);
            _repositoryMock.Setup(r => r.DeleteAsync(coffeeShopId)).Returns(Task.CompletedTask);

            // Act
            var response = await handler.Handle(command, default);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Equal("Coffee shop deleted successfully.", response.Message);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResponse_WhenCoffeeShopDoesNotExist()
        {
            // Arrange
            var handler = new DeleteCoffeeShopCommandHandler(_repositoryMock.Object);
            var coffeeShopId = Guid.NewGuid();
            var command = new DeleteCoffeeShopCommand(coffeeShopId);

            // Mock the repository to return null for the given coffeeShopId
            _repositoryMock.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id == coffeeShopId)))
                .ReturnsAsync((CoffeeShop?)null);

            // Act
            var response = await handler.Handle(command, default);

            // Assert
            Assert.False(response.IsSuccess, "Expected IsSuccess to be false when coffee shop does not exist.");
        }
    }
}