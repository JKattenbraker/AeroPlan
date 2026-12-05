using AeroPlan.API.Middleware;
using AeroPlan.Core.Interfaces;
using AeroPlan.Core.Services;
using AeroPlan.Infrastructure.Data;
using AeroPlan.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Error handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Database configuration
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is empty.");
}

builder.Services.AddDbContext<AeroPlanDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repository registrations
builder.Services.AddScoped<
    IAircraftRepository,
    AircraftRepository>();

// Business service registrations
builder.Services.AddScoped<
    IAircraftService,
    AircraftService>();

var app = builder.Build();

// Error handling middleware
app.UseExceptionHandler();
app.UseStatusCodePages();

// Development tools
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTP middleware
app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

// Controller endpoints
app.MapControllers();

app.Run();

public partial class Program
{
}