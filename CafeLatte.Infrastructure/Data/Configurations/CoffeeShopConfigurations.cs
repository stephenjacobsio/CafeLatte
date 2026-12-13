using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CafeLatte.Domain.Models;

namespace CafeLatte.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configures the CoffeeShop entity for the database context.
    /// </summary>
    public class CoffeeShopConfiguration : IEntityTypeConfiguration<CoffeeShop>
    {
        public void Configure(EntityTypeBuilder<CoffeeShop> builder)
        {
            ConfigureKeys(builder);
            ConfigureProperties(builder);
        }

        /// <summary>
        /// Configures primary keys for the CoffeeShop entity.
        /// </summary>
        private static void ConfigureKeys(EntityTypeBuilder<CoffeeShop> builder)
        {
            builder.HasKey(cs => cs.Id);

            builder.Property(cs => cs.Id)
                .ValueGeneratedOnAdd();
        }

        /// <summary>
        /// Configures properties for the CoffeeShop entity.
        /// </summary>
        private static void ConfigureProperties(EntityTypeBuilder<CoffeeShop> builder)
        {
            builder.Property(cs => cs.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(cs => cs.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(cs => cs.OpeningTime)
                .IsRequired();

            builder.Property(cs => cs.ClosingTime)
                .IsRequired();

            builder.Property(cs => cs.Location)
                .HasMaxLength(200);

            builder.Property(cs => cs.Rating)
                .HasPrecision(3, 1);
        }
    }
}