using Microsoft.OpenApi.Models;

namespace CafeLatte.API.Configuration;

/// <summary>
/// Provides extension methods for configuring Swagger in the application.
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// Adds and configures Swagger for the API.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "CoffeeShop API",
                Version = "v1",
                Description = "API for managing coffee shops"
            });
        });

        return services;
    }
}