using Microsoft.EntityFrameworkCore;
using CafeLatte.Domain.Models;
using CafeLatte.Infrastructure.Data.Configurations;

namespace CafeLatte.Infrastructure.Data
{
    /// <summary>
    /// Represents the database context for the CoffeeShop application.
    /// </summary>
    public class CoffeeShopContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CoffeeShopContext"/> class.
        /// </summary>
        /// <param name="options">The options for configuring the context.</param>
        public CoffeeShopContext(DbContextOptions<CoffeeShopContext> options) : base(options) { }

        /// <summary>
        /// Gets or sets the CoffeeShops DbSet.
        /// </summary>
        public DbSet<CoffeeShop> CoffeeShops { get; set; } = null!;

        /// <summary>
        /// Configures the model for the context.
        /// </summary>
        /// <param name="modelBuilder">The model builder used to configure the entities.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ApplyEntityConfigurations(modelBuilder);
        }

        /// <summary>
        /// Applies entity configurations using the ModelBuilder.
        /// </summary>
        /// <param name="modelBuilder">The model builder to configure entities.</param>
        private static void ApplyEntityConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CoffeeShopConfiguration());
        }
    }
}g