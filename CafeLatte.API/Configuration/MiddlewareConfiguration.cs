using CafeLatte.API.Middleware;

namespace CafeLatte.API.Configuration
{
    /// <summary>
    /// Configures the middleware pipeline.
    /// </summary>
    public static class MiddlewareConfiguration
    {
        /// <summary>
        /// Configures the middleware pipeline.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        public static void ConfigureMiddleware(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }
    }
}