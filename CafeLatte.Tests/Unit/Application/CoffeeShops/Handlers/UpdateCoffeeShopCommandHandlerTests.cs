using AutoMapper;
using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;
using CafeLatte.Application.CoffeeShops.Handlers;
using CafeLatte.Domain.Interfaces;
using CafeLatte.Domain.Models;
using Moq;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Handlers
{
    public class UpdateCoffeeShopCommandHandlerTests
    {
        private readonly Mock<ICoffeeShopRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;

        public UpdateCoffeeShopCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICoffeeShopRepository>();
            _mapperMock = new Mock<IMapper>();
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessResponse_WhenCoffeeShopExists()
        {
            // Arrange
            var handler = new UpdateCoffeeShopCommandHandler(_repositoryMock.Object, _mapperMock.Object);

            var updateDto = new CoffeeShopDetailsDto
            {
                Id = Guid.NewGuid(),
                Name = "Updated Cafe",
                Rating = 4.0
            };
            var command = new UpdateCoffeeShopCommand(updateDto);

            var existingCoffeeShop = new CoffeeShop(updateDto.Id, "Old Cafe", "123 Street", TimeSpan.Zero, TimeSpan.FromHours(8));
            var updatedCoffeeShop = new CoffeeShop(updateDto.Id, "Updated Cafe", "123 Street", TimeSpan.Zero, TimeSpan.FromHours(8));
            var updatedDto = new CoffeeShopDetailsDto
            {
                Id = updateDto.Id,
                Name = "Updated Cafe",
                Rating = 4.0
            };

            // Mock repository
            _repositoryMock.Setup(r => r.GetByIdAsync(updateDto.Id))
                .ReturnsAsync(existingCoffeeShop);
            _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<CoffeeShop>()))
                .Returns(Task.CompletedTask);

            // Mock mapper
            _mapperMock.Setup(m => m.Map(updateDto, existingCoffeeShop))
                .Returns(updatedCoffeeShop);
            _mapperMock.Setup(m => m.Map<CoffeeShopDetailsDto>(It.IsAny<CoffeeShop>()))
                .Returns(updatedDto);

            // Act
            var response = await handler.Handle(command, default);

            // Assert
            Assert.True(response.IsSuccess, "Expected IsSuccess to be true.");
            Assert.NotNull(response.Data);
            Assert.Equal("Updated Cafe", response.Data!.Name);
            Assert.Equal(4.0, response.Data!.Rating);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureResponse_WhenCoffeeShopDoesNotExist()
        {
            // Arrange
            var handler = new UpdateCoffeeShopCommandHandler(_repositoryMock.Object, _mapperMock.Object);
            var updateDto = new CoffeeShopDetailsDto() { Id = Guid.NewGuid(), Name = "Updated Cafe" };
            var command = new UpdateCoffeeShopCommand(updateDto);

            _repositoryMock.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync((CoffeeShop?)null);

            // Act
            var response = await handler.Handle(command, default);

            // Assert
            Assert.False(response.IsSuccess);
            Assert.Contains("does not exist", response.Message);
        }
    }
}