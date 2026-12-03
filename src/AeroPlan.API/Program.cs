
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
