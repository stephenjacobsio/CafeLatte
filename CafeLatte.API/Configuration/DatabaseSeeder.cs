using CafeLatte.Infrastructure.Data;

namespace CafeLatte.API.Configuration
{
    /// <summary>
    /// Utility class for seeding the database with initial data.
    /// </summary>
    public static class DatabaseSeeder
    {
        
        //TODO: Make SeedDatabase method async
        
        /// <summary>
        /// Seeds the database with initial data.
        /// </summary>
        /// <param name="app"></param>
        public static void SeedDatabase(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            var context = serviceProvider.GetRequiredService<CoffeeShopContext>();

            var seedFilePath = app.Configuration["SeedData:CoffeeShopsFilePath"];
            if (!string.IsNullOrWhiteSpace(seedFilePath))
            {
                SeedData.InitializeAsync(context, seedFilePath).Wait();
            }
        }
    }
}