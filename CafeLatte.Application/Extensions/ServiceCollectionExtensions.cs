using CafeLatte.Application.CoffeeShops.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CafeLatte.Application.Extensions;

/// <summary>
/// Provides extension methods for registering application-layer services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers application-layer services into the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICoffeeShopService, CoffeeShopService>();

        return services;
    }
}