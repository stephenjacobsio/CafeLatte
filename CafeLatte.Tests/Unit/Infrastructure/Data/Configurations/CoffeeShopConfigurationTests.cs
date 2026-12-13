using CafeLatte.Domain.Models;
using CafeLatte.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CafeLatte.Tests.Unit.Infrastructure.Data.Configurations
{
    public class CoffeeShopConfigurationTests
    {
        [Fact]
        public void Configure_ShouldConfigureCoffeeShopEntity()
        {
            // Arrange
            var builder = new ModelBuilder(new Microsoft.EntityFrameworkCore.Metadata.Conventions.ConventionSet());
            var configuration = new CoffeeShopConfiguration();

            // Act
            configuration.Configure(builder.Entity<CoffeeShop>());

            // Assert
            var model = builder.Model.FindEntityType(typeof(CoffeeShop));
            Assert.NotNull(model);
            Assert.NotNull(model.FindPrimaryKey());
            Assert.Equal("CoffeeShop", model.GetTableName());
            Assert.NotNull(model.FindProperty(nameof(CoffeeShop.Name)));
            Assert.NotNull(model.FindProperty(nameof(CoffeeShop.Address)));
        }
    }
}