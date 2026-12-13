using Microsoft.Extensions.Logging;
using System.Text.Json;
using CafeLatte.Domain.Models;

namespace CafeLatte.Infrastructure.Data
{
    /// <summary>
    /// Provides methods for seeding the database with initial data.
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Initializes the database with seed data.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="seedFilePath"></param>
        /// <param name="logger"></param>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static async Task InitializeAsync(CoffeeShopContext context, string seedFilePath, ILogger? logger = null)
        {
            logger?.LogInformation("Checking for seed file at {SeedFilePath}", Path.GetFullPath(seedFilePath));

            if (context.CoffeeShops.Any())
            {
                logger?.LogInformation("Database already contains data. Skipping seeding.");
                return;
            }

            if (!File.Exists(seedFilePath))
            {
                logger?.LogError("Seed file not found: {SeedFilePath}", seedFilePath);
                throw new FileNotFoundException($"Seed file not found: {seedFilePath}");
            }

            var coffeeShops = DeserializeSeedFile(seedFilePath, logger);

            if (coffeeShops.Count == 0)
            {
                logger?.LogWarning("Seed file contains no valid data.");
                throw new InvalidOperationException("Seed file contains no valid data.");
            }

            await context.CoffeeShops.AddRangeAsync(coffeeShops);
            await context.SaveChangesAsync();

            logger?.LogInformation("Database successfully seeded.");
        }

        /// <summary>
        /// Deserializes the seed file into a list of CoffeeShop entities.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        private static List<CoffeeShop> DeserializeSeedFile(string filePath, ILogger? logger)
        {
            try
            {
                var json = File.ReadAllText(filePath);
                var data = JsonSerializer.Deserialize<List<CoffeeShop>>(json);
                return data ?? new List<CoffeeShop>();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Error while deserializing seed file.");
                throw;
            }
        }
    }
}