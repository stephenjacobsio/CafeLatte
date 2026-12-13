using CafeLatte.API.Middleware.Helpers;
using CafeLatte.Application.Extensions;
using CafeLatte.Infrastructure.Extensions;
using FluentValidation.AspNetCore;

namespace CafeLatte.API.Configuration
{
    /// <summary>
    /// Utility class for configuring services.
    /// </summary>
    public static class ServiceConfiguration
    {
        /// <summary>
        /// Configures services for the application.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // TODO: Break down the configuration into smaller methods
            // Add services from the API layer
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerConfiguration();
            
            // Add services from other layers
            services.AddInfrastructureServices(configuration);
            services.AddApplicationServices();
            
            // Add services for validation, mapping, and MediatR
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddFluentValidationAutoValidation();
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
            });
            
            // Add services for configuration
            services.Configure<ApplicationSettings>(
                configuration.GetSection("ApplicationSettings"));
            
            // Register custom services for exception handling middleware helpers
            services.AddSingleton<IExceptionToStatusCodeMapper, ExceptionToStatusCodeMapper>();
            services.AddSingleton<IErrorResponseBuilder, ErrorResponseBuilder>();
        }
    }
}