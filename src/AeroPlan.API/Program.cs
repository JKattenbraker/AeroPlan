using AeroPlan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using AeroPlan.API.Middleware;
using AeroPlan.Core.Interfaces;
using AeroPlan.Core.Services;
using AeroPlan.Infrastructure.Repositories;


// Create the application builder
var builder = WebApplication.CreateBuilder(args);

// ==================================================
// SERVICE REGISTRATION
// ==================================================

// Register API controllers
builder.Services.AddControllers();

// Register OpenAPI documentation
builder.Services.AddOpenApi();

// Register standardized API error responses
builder.Services.AddProblemDetails();

// Register the global exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string: "
        + "'DefaultConnection' not found.");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string: 'DefaultConnection' is empty.");
}

builder.Services.AddDbContext<AeroPlanDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IAircraftService, AircraftService>();


// Build the application
var app = builder.Build();

// ==================================================
// HTTP REQUEST PIPELINE
// ==================================================

// Handle unhandled application exceptions
app.UseExceptionHandler();

// Provide standardized responses for HTTP errors
app.UseStatusCodePages();

// Enable OpenAPI documentation in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enable frontend hosting
app.UseDefaultFiles();
app.UseStaticFiles();

// Enable endpoint routing
app.UseRouting();

// Map controller endpoints
app.MapControllers();

// Start the application
app.Run();

// Expose the entry point for integration testing
public partial class Program
{
}
