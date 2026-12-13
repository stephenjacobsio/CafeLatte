using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Commands;

public class UpdateCoffeeShopCommandTests
{
    [Fact]
    public void Constructor_Should_InitializeProperties()
    {
        // Arrange
        var updateDto = new CoffeeShopDetailsDto()
        {
            Id = Guid.NewGuid(),
            Name = "Test CoffeeShop",
            Address = "123 Test Address",
            OpeningTime = TimeSpan.FromHours(8),
            ClosingTime = TimeSpan.FromHours(22),
            Location = "Test Location",
            Rating = 4.5
        };

        // Act
        var command = new UpdateCoffeeShopCommand(updateDto);

        // Assert
        Assert.NotNull(command.CoffeeShopDto);
        Assert.Equal(updateDto, command.CoffeeShopDto);
    }

    [Fact]
    public void Constructor_Should_ThrowException_When_DtoIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new UpdateCoffeeShopCommand(null!));
    }
}