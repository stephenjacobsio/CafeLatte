using CafeLatte.Domain.Models;
using CafeLatte.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace CafeLatte.Tests.Unit.Infrastructure.Data
{
    public class SeedDataTests
    {
        private async Task<CoffeeShopContext> CreateInMemoryContextAsync()
        {
            var options = new DbContextOptionsBuilder<CoffeeShopContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Ensure unique DB per test
                .Options;

            var context = new CoffeeShopContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }

        [Fact]
        public async Task InitializeAsync_ShouldSeedDatabase_WhenEmpty()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var filePath = Path.Combine(AppContext.BaseDirectory, "testSeedData.json");
            var testData = "[{\"Id\": \"3e79cbd3-5219-4860-a8f1-7ddedeb2cd3c\", \"Name\": \"Coffee A\", \"Address\": \"123 Street\", \"OpeningTime\": \"08:00\", \"ClosingTime\": \"20:00\", \"Rating\": 4.5}]";

            await File.WriteAllTextAsync(filePath, testData);

            try
            {
                // Act
                await SeedData.InitializeAsync(context, filePath);

                // Assert
                Assert.Single(context.CoffeeShops);
                Assert.Equal("Coffee A", context.CoffeeShops.First().Name);
            }
            finally
            {
                File.Delete(filePath); // Clean up after the test
            }
        }

        [Fact]
        public async Task InitializeAsync_ShouldNotSeedDatabase_WhenAlreadyPopulated()
        {
            // Arrange: Configure an in-memory database
            var options = new DbContextOptionsBuilder<CoffeeShopContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            await using var context = new CoffeeShopContext(options);

            // Seed the database initially
            context.CoffeeShops.AddRange(new[]
            {
                new CoffeeShop(Guid.NewGuid(), "Coffee A", "123 Main St", TimeSpan.FromHours(8), TimeSpan.FromHours(20)),
                new CoffeeShop(Guid.NewGuid(), "Coffee B", "123 Street", TimeSpan.FromHours(8), TimeSpan.FromHours(20))
            });
            await context.SaveChangesAsync();

            // Act: Call the SeedData method
            await SeedData.InitializeAsync(context, "path/to/seed.json", Mock.Of<ILogger>());

            // Assert: Verify no additional records were added
            var coffeeShops = await context.CoffeeShops.ToListAsync();
            Assert.Equal(2, coffeeShops.Count);
        }

        [Fact]
        public async Task InitializeAsync_ShouldThrowException_WhenFileNotFound()
        {
            // Arrange
            var context = await CreateInMemoryContextAsync();
            var nonExistentPath = Path.Combine(AppContext.BaseDirectory, "nonexistent.json");

            // Ensure file does not exist
            if (File.Exists(nonExistentPath))
                File.Delete(nonExistentPath);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<FileNotFoundException>(() =>
                SeedData.InitializeAsync(context, nonExistentPath));

            Assert.Equal($"Seed file not found: {nonExistentPath}", exception.Message);
        }
    }
}