using CafeLatte.Application.CoffeeShops.Commands;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Commands;

public class DeleteCoffeeShopCommandTests
{
    [Fact]
    public void Constructor_ThrowsArgumentException_WhenIdIsEmpty()
    {
        // Arrange
        var emptyId = Guid.Empty;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new DeleteCoffeeShopCommand(emptyId));
        Assert.Equal("ID cannot be an empty GUID. (Parameter 'id')", exception.Message);
    }

    [Fact]
    public void Constructor_SetsId_WhenIdIsValid()
    {
        // Arrange
        var validId = Guid.NewGuid();

        // Act
        var command = new DeleteCoffeeShopCommand(validId);

        // Assert
        Assert.Equal(validId, command.Id);
    }
}