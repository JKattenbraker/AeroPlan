
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using AeroPlan.IntegrationTests.Fixtures;

namespace AeroPlan.IntegrationTests.Controllers;

public class HealthControllerTests
    : IClassFixture<AeroPlanWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthControllerTests(
        AeroPlanWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        // Arrange
        const string endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task GetHealth_ReturnsJson()
    {
        // Arrange
        const string endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        Assert.Equal(
            "application/json",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetHealth_ReturnsCorrectApplicationName()
    {
        // Arrange
        const string endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);
        var content = await response.Content.ReadAsStringAsync();

        using var json = JsonDocument.Parse(content);

        // Assert
        Assert.Equal(
            "AeroPlan",
            json.RootElement.GetProperty("application").GetString());
    }

    [Fact]
    public async Task GetHealth_ReturnsHealthyStatus()
    {
        // Arrange
        const string endpoint = "/api/health";

        // Act
        var response = await _client.GetAsync(endpoint);
        var content = await response.Content.ReadAsStringAsync();

        using var json = JsonDocument.Parse(content);

        // Assert
        Assert.Equal(
            "Healthy",
            json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task GetHealth_ReturnsValidUtcTimestamp()
    {
        // Arrange
        const string endpoint = "/api/health";
        var beforeRequest = DateTime.UtcNow;

        // Act
        var response = await _client.GetAsync(endpoint);
        var content = await response.Content.ReadAsStringAsync();

        using var json = JsonDocument.Parse(content);

        var timestamp = json.RootElement
            .GetProperty("timestamp")
            .GetDateTime();

        var afterRequest = DateTime.UtcNow;

        // Assert
        Assert.Equal(DateTimeKind.Utc, timestamp.Kind);

        Assert.InRange(
            timestamp,
            beforeRequest,
            afterRequest);
    }

    [Fact]
    public async Task GetUnknownEndpoint_ReturnsNotFound()
    {
        // Arrange
        const string endpoint = "/api/nonexistent";

        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }
}
