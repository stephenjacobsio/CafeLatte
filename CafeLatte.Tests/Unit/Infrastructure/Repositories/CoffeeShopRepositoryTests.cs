using CafeLatte.Domain.Models;
using CafeLatte.Infrastructure.Data;
using CafeLatte.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CafeLatte.Tests.Unit.Infrastructure.Repositories
{
    public class CoffeeShopRepositoryTests
    {
        private static async Task<CoffeeShopContext> CreateInMemoryContextAsync()
        {
            var options = new DbContextOptionsBuilder<CoffeeShopContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Ensure unique DB for each test
                .Options;

            var context = new CoffeeShopContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task AddAsync_ShouldAddCoffeeShop()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var repository = new CoffeeShopRepository(context);
            var coffeeShop = new CoffeeShop(Guid.NewGuid(), "Coffee A", "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20));

            // Act
            await repository.AddAsync(coffeeShop);

            // Assert
            var allShops = await context.CoffeeShops.ToListAsync();
            Assert.Single(allShops);
            Assert.Equal("Coffee A", allShops.First().Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCoffeeShop_WhenExists()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var repository = new CoffeeShopRepository(context);
            var coffeeShop = new CoffeeShop(Guid.NewGuid(), "Coffee A", "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20));
            await context.CoffeeShops.AddAsync(coffeeShop);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByIdAsync(coffeeShop.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Coffee A", result.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveCoffeeShop_WhenExists()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var repository = new CoffeeShopRepository(context);
            var coffeeShop = new CoffeeShop(Guid.NewGuid(), "Coffee A", "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20));
            await context.CoffeeShops.AddAsync(coffeeShop);
            await context.SaveChangesAsync();

            // Assert initial state
            var initialCount = await context.CoffeeShops.CountAsync();
            Assert.Equal(1, initialCount);

            // Act
            await repository.DeleteAsync(coffeeShop.Id);

            // Assert final state
            var remainingShops = await context.CoffeeShops.ToListAsync();
            Assert.Empty(remainingShops);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDoNothing_WhenCoffeeShopDoesNotExist()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var repository = new CoffeeShopRepository(context);

            // Act
            await repository.DeleteAsync(Guid.NewGuid()); // Pass a random GUID

            // Assert
            var allShops = await context.CoffeeShops.ToListAsync();
            Assert.Empty(allShops);
        }
    }
}