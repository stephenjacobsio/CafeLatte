using CafeLatte.API.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configure services
//TODO: Make ConfigureServicesAsync
ServiceConfiguration.ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

// Seed database
//TODO: Make SeedDatabaseAsync
DatabaseSeeder.SeedDatabase(app);

// Configure middleware
//TODO: Make ConfigureMiddlewareAsync
MiddlewareConfiguration.ConfigureMiddleware(app, app.Environment);

app.Run();