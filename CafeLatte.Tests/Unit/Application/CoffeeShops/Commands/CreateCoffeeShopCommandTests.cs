using CafeLatte.Application.CoffeeShops.Commands;
using CafeLatte.Application.CoffeeShops.DTOs;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Commands;

public class CreateCoffeeShopCommandTests
{
    [Fact]
    public void Constructor_Should_InitializeProperties()
    {
        // Arrange
        var createDto = new CreateCoffeeShopDto
        {
            Name = "New CoffeeShop",
            Address = "123 Test Address",
            OpeningTime = TimeSpan.FromHours(7),
            ClosingTime = TimeSpan.FromHours(23),
            Location = "Test Location",
            Rating = 4.0
        };

        // Act
        var command = new CreateCoffeeShopCommand(createDto);

        // Assert
        Assert.NotNull(command.CoffeeShopDto);
        Assert.Equal(createDto, command.CoffeeShopDto);
    }

    [Fact]
    public void Constructor_Should_ThrowException_When_DtoIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new CreateCoffeeShopCommand(null!));
    }
}