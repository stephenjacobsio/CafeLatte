using CafeLatte.Domain.Models;

namespace CafeLatte.Tests.Unit.Domain.Models
{
    public class CoffeeShopBaseTests
    {
        [Fact]
        public void IsOpen_ShouldReturnTrue_WhenWithinOperatingHours()
        {
            // Arrange
            var coffeeShop = new TestCoffeeShopBase(
                id: Guid.NewGuid(),
                name: "Test Coffee Shop",
                address: "123 Main St",
                openingTime: new TimeSpan(8, 0, 0),
                closingTime: new TimeSpan(20, 0, 0));

            var currentTime = new TimeSpan(10, 0, 0);

            // Act
            var result = coffeeShop.IsOpen(currentTime);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsOpen_ShouldReturnFalse_WhenOutsideOperatingHours()
        {
            // Arrange
            var coffeeShop = new TestCoffeeShopBase(
                id: Guid.NewGuid(),
                name: "Test Coffee Shop",
                address: "123 Main St",
                openingTime: new TimeSpan(8, 0, 0),
                closingTime: new TimeSpan(20, 0, 0));

            var currentTime = new TimeSpan(21, 0, 0);

            // Act
            var result = coffeeShop.IsOpen(currentTime);

            // Assert
            Assert.False(result);
        }
    }

    // Test implementation for CoffeeShopBase (because it's abstract)
    internal class TestCoffeeShopBase : CoffeeShopBase
    {
        public TestCoffeeShopBase(Guid id, string name, string address, TimeSpan openingTime, TimeSpan closingTime, string? location = null, double? rating = null)
            : base(id, name, address, openingTime, closingTime, location, rating)
        {
        }
    }
}