using CafeLatte.Application.CoffeeShops.Queries;

namespace CafeLatte.Tests.Unit.Application.CoffeeShops.Queries;

public class GetCoffeeShopsQueryTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenMinRatingIsInvalid(double invalidMinRating)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new GetCoffeeShopsQuery(null, invalidMinRating));
        Assert.Equal("Minimum rating must be between 0 and 5. (Parameter 'minRating')", exception.Message);
    }

    [Fact]
    public void Constructor_SetsProperties_WhenValidArgumentsAreProvided()
    {
        // Arrange
        bool? isOpen = true;
        double? minRating = 4.5;

        // Act
        var query = new GetCoffeeShopsQuery(isOpen, minRating);

        // Assert
        Assert.Equal(isOpen, query.IsOpen);
        Assert.Equal(minRating, query.MinRating);
    }

    [Fact]
    public void Constructor_AllowsNullFilters()
    {
        // Act
        var query = new GetCoffeeShopsQuery();

        // Assert
        Assert.Null(query.IsOpen);
        Assert.Null(query.MinRating);
    }
}