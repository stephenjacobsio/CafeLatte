using CafeLatte.Infrastructure.Data;
using CafeLatte.Infrastructure.Repositories;
using CafeLatte.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CafeLatte.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for registering infrastructure-related services.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers infrastructure services such as DbContext and repositories.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            RegisterDbContext(services, configuration);
            RegisterRepositories(services);

            return services;
        }

        /// <summary>
        /// Registers the application's DbContext.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="configuration">The application configuration.</param>
        private static void RegisterDbContext(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("CoffeeShopDatabase");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'CoffeeShopDatabase' is not configured.");
            }

            services.AddDbContext<CoffeeShopContext>(options =>
                options.UseSqlite(connectionString));
        }

        /// <summary>
        /// Registers application repositories.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<ICoffeeShopRepository, CoffeeShopRepository>();
        }
    }
}