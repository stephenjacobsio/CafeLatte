using CafeLatte.Application.CoffeeShops.Queries;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Queries;

public class GetCoffeeShopByIdQueryTests
{
    [Fact]
    public void Constructor_ThrowsArgumentException_WhenIdIsEmpty()
    {
        // Arrange
        var emptyId = Guid.Empty;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new GetCoffeeShopByIdQuery(emptyId));
        Assert.Equal("The coffee shop ID must not be empty. (Parameter 'id')", exception.Message);
    }

    [Fact]
    public void Constructor_SetsId_WhenIdIsValid()
    {
        // Arrange
        var validId = Guid.NewGuid();

        // Act
        var query = new GetCoffeeShopByIdQuery(validId);

        // Assert
        Assert.Equal(validId, query.Id);
    }
}