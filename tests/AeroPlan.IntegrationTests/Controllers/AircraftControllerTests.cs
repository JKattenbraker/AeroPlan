using System.Net;
using System.Net.Http.Json;
using AeroPlan.API.DTOs.Aircraft;
using AeroPlan.Core.Enums;
using AeroPlan.Core.Models;
using AeroPlan.Infrastructure.Data;
using AeroPlan.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AeroPlan.IntegrationTests.Controllers
{
    public class AircraftControllerTests : IClassFixture<AircraftApiFactory>, IAsyncLifetime
    {
        private readonly AircraftApiFactory _factory;
        private readonly HttpClient _client;
        private readonly List<int> _createdAircraftIds = new();
        private readonly List<int> _createdFlightPlanIds = new();

        private bool _databaseInitialized;

        public AircraftControllerTests(AircraftApiFactory factory)
        {
            _factory = factory;

            _client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost"),
                    AllowAutoRedirect = false
                }
            );
        }

        public async Task InitializeAsync()
        {
            await _factory.InitializeDatabaseAsync();

            _databaseInitialized = true;
        }

        public async Task DisposeAsync()
        {
            try
            {
                if (_databaseInitialized)
                {
                    using var scope = _factory.Services.CreateScope();

                    var context = scope.ServiceProvider
                        .GetRequiredService<AeroPlanDbContext>();

                    if (_createdFlightPlanIds.Count > 0)
                    {
                        await context.FlightPlans
                            .Where(f => _createdFlightPlanIds.Contains(f.FlightPlanId))
                            .ExecuteDeleteAsync();
                    }

                    if (_createdAircraftIds.Count > 0)
                    {
                        await context.Aircraft
                            .Where(a => _createdAircraftIds.Contains(a.AircraftId))
                            .ExecuteDeleteAsync();
                    }
                }
            }
            finally
            {
                _client.Dispose();
            }
        }

        private async Task<Aircraft> CreateAircraftAsync(string name = "Integration Test Aircraft", string model = "Cessna 172", AircraftStatus status = AircraftStatus.Available)
        {
            if (!_databaseInitialized)
            {
                throw new InvalidOperationException("The test database is not initialized.");
            }
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var now = DateTime.UtcNow;

            Aircraft aircraft = new Aircraft
            {
                Name = name,
                Model = model,
                Status = status,
                CreatedAt = now,
                UpdatedAt = now
            };

            await context.Aircraft.AddAsync(aircraft);

            await context.SaveChangesAsync();

            _createdAircraftIds.Add(aircraft.AircraftId);

            return aircraft;
        }

        private async Task<FlightPlan> CreateFlightPlanAsync(int aircraftId, string name = "Integration Test Flight Plan")
        {
            if (!_databaseInitialized)
            {
                throw new InvalidOperationException("The database is not initialized.");
            }

            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var now = DateTime.UtcNow;

            var flightPlan = new FlightPlan
            {
                AircraftId = aircraftId,
                Name = name,
                Status = FlightPlanStatus.Draft,
                Revision = 1,
                CreatedAt = now,
                UpdatedAt = now
            };

            await context.FlightPlans.AddAsync(flightPlan);

            await context.SaveChangesAsync();

            _createdFlightPlanIds.Add(flightPlan.FlightPlanId);

            return flightPlan;

        }

        [Fact]
        public void Database_UsesIsolatedTestDatabase()
        {
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var connection = context.Database.GetDbConnection();

            Assert.Equal("AeroPlan_Test", connection.Database);
            Assert.Equal(@"(localdb)\AeroPlan", connection.DataSource);
        }

        [Fact]
        public async Task GetById_ExistingAircraft_ReturnsAircraft()
        {
            // Arrange
            var aircraft = await CreateAircraftAsync();

            // Act
            using var response = await _client.GetAsync(
                $"/api/aircraft/{aircraft.AircraftId}"
            );

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(result);
            Assert.Equal(aircraft.AircraftId, result.AircraftId);
            Assert.Equal(aircraft.Name, result.Name);
            Assert.Equal(aircraft.Model, result.Model);
            Assert.Equal(aircraft.Status, result.Status);
            Assert.Equal(aircraft.CreatedAt, result.CreatedAt);
            Assert.Equal(aircraft.UpdatedAt, result.UpdatedAt);
        }

        [Fact]
        public async Task GetAll_ReturnsAircraft()
        {
            // Arrange
            var aircraft1 = await CreateAircraftAsync(
                name: "Training Aircraft A");

            var aircraft2 = await CreateAircraftAsync(
                name: "Training Aircraft B");

            // Act
            using var response = await _client.GetAsync("/api/aircraft");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<List<AircraftResponse>>();

            Assert.NotNull(result);

            Assert.Contains(result,
                a => a.AircraftId == aircraft1.AircraftId);

            Assert.Contains(result,
                a => a.AircraftId == aircraft2.AircraftId);
        }

        [Fact]
        public async Task GetById_MissingAircraft_ReturnsNotFound()
        {
            // Act
            using var response = await _client.GetAsync(
                $"/api/aircraft/{int.MaxValue}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(404, problem.Status);
            Assert.Equal("Not Found", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetById_InvalidId_ReturnsBadRequest(int aircraftId)
        {
            // Act
            using var response = await _client.GetAsync(
                $"/api/aircraft/{aircraftId}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);
            Assert.Equal("Validation Error", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Fact]
        public async Task Create_ValidAircraft_ReturnsCreated()
        {
            // Arrange
            var request = new CreateAircraftRequest
            {
                Name = "New Integration Test Aircraft",
                Model = "Cessna 172",
                Status = AircraftStatus.Available
            };

            // Act
            using var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                request);

            var result = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            // Track the created aircraft before further assertions.
            if (response.IsSuccessStatusCode &&
                result is not null &&
                result.AircraftId > 0)
            {
                _createdAircraftIds.Add(result.AircraftId);
            }

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(result);
            Assert.True(result.AircraftId > 0);
            Assert.Equal(request.Name, result.Name);
            Assert.Equal(request.Model, result.Model);
            Assert.Equal(AircraftStatus.Available, result.Status);
            Assert.Equal(result.CreatedAt, result.UpdatedAt);
            Assert.Equal(DateTimeKind.Utc, result.CreatedAt.Kind);

            // Verify Location header
            Assert.NotNull(response.Headers.Location);

            Assert.EndsWith(
                $"/{result.AircraftId}",
                response.Headers.Location.ToString());

            // Verify database persistence
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var persisted = await context.Aircraft
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    a => a.AircraftId == result.AircraftId);

            Assert.NotNull(persisted);
            Assert.Equal(request.Name, persisted.Name);
            Assert.Equal(request.Model, persisted.Model);
            Assert.Equal(AircraftStatus.Available, persisted.Status);
            Assert.Equal(result.CreatedAt, persisted.CreatedAt);
            Assert.Equal(result.UpdatedAt, persisted.UpdatedAt);
        }

        [Fact]
        public async Task Create_WhitespaceInput_TrimsNameAndModel()
        {
            // Arrange
            var request = new CreateAircraftRequest
            {
                Name = "  Training Aircraft  ",
                Model = "  Piper PA-28  ",
                Status = AircraftStatus.Available
            };

            // Act
            using var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                request);

            var result = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            if (response.IsSuccessStatusCode &&
                result is not null &&
                result.AircraftId > 0)
            {
                _createdAircraftIds.Add(result.AircraftId);
            }

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(result);
            Assert.Equal("Training Aircraft", result.Name);
            Assert.Equal("Piper PA-28", result.Model);

            // Verify database persistence
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var persisted = await context.Aircraft
                .AsNoTracking()
                .SingleAsync(a => a.AircraftId == result.AircraftId);

            Assert.Equal("Training Aircraft", persisted.Name);
            Assert.Equal("Piper PA-28", persisted.Model);
        }

        [Theory]
        [InlineData("", "Cessna 172", AircraftStatus.Available)]
        [InlineData("Training Aircraft", "", AircraftStatus.Available)]
        [InlineData("Training Aircraft", "Cessna 172", (AircraftStatus)999)]
        [InlineData("Training Aircraft", "Cessna 172", null)]
        public async Task Create_InvalidInput_ReturnsBadRequest(
            string name,
            string model,
            AircraftStatus? status)
        {
            // Arrange
            var request = new CreateAircraftRequest
            {
                Name = name,
                Model = model,
                Status = status
            };

            // Act
            using var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);
        }

        [Fact]
        public async Task Update_ValidAircraft_ReturnsUpdatedAircraft()
        {
            // Arrange
            var aircraft = await CreateAircraftAsync();

            var originalCreatedAt = aircraft.CreatedAt;
            var originalUpdatedAt = aircraft.UpdatedAt;

            var request = new UpdateAircraftRequest
            {
                Name = "  Updated Aircraft  ",
                Model = "  Piper PA-28  ",
                Status = AircraftStatus.Unavailable
            };

            // Act
            using var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{aircraft.AircraftId}",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(result);
            Assert.Equal(aircraft.AircraftId, result.AircraftId);
            Assert.Equal("Updated Aircraft", result.Name);
            Assert.Equal("Piper PA-28", result.Model);
            Assert.Equal(AircraftStatus.Unavailable, result.Status);
            Assert.Equal(originalCreatedAt, result.CreatedAt);
            Assert.True(result.UpdatedAt >= originalUpdatedAt);
            Assert.Equal(DateTimeKind.Utc, result.UpdatedAt.Kind);

            // Verify database persistence
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var persisted = await context.Aircraft
                .AsNoTracking()
                .SingleAsync(a => a.AircraftId == aircraft.AircraftId);

            Assert.Equal(result.Name, persisted.Name);
            Assert.Equal(result.Model, persisted.Model);
            Assert.Equal(result.Status, persisted.Status);
            Assert.Equal(originalCreatedAt, persisted.CreatedAt);
            Assert.Equal(result.UpdatedAt, persisted.UpdatedAt);
        }

        [Fact]
        public async Task Update_MissingAircraft_ReturnsNotFound()
        {
            // Arrange
            var request = new UpdateAircraftRequest
            {
                Name = "Updated Aircraft",
                Model = "Piper PA-28",
                Status = AircraftStatus.Available
            };

            // Act
            using var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{int.MaxValue}",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(404, problem.Status);
            Assert.Equal("Not Found", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Theory]
        [InlineData("", "Piper PA-28", AircraftStatus.Unavailable)]
        [InlineData("Updated Aircraft", "", AircraftStatus.Unavailable)]
        [InlineData("Updated Aircraft", "Piper PA-28", (AircraftStatus)999)]
        [InlineData("Updated Aircraft", "Piper PA-28", null)]
        public async Task Update_InvalidInput_DoesNotModifyAircraft(
            string name,
            string model,
            AircraftStatus? status)
        {
            // Arrange
            var aircraft = await CreateAircraftAsync();

            var request = new UpdateAircraftRequest
            {
                Name = name,
                Model = model,
                Status = status
            };

            // Act
            using var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{aircraft.AircraftId}",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);

            // Verify original database values remain unchanged
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var persisted = await context.Aircraft
                .AsNoTracking()
                .SingleAsync(a => a.AircraftId == aircraft.AircraftId);

            Assert.Equal(aircraft.Name, persisted.Name);
            Assert.Equal(aircraft.Model, persisted.Model);
            Assert.Equal(aircraft.Status, persisted.Status);
            Assert.Equal(aircraft.CreatedAt, persisted.CreatedAt);
            Assert.Equal(aircraft.UpdatedAt, persisted.UpdatedAt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Update_InvalidId_ReturnsBadRequest(int aircraftId)
        {
            // Arrange
            var request = new UpdateAircraftRequest
            {
                Name = "Updated Aircraft",
                Model = "Piper PA-28",
                Status = AircraftStatus.Available
            };

            // Act
            using var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{aircraftId}",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);
            Assert.Equal("Validation Error", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Fact]
        public async Task Delete_UnassignedAircraft_ReturnsNoContent()
        {
            // Arrange
            var aircraft = await CreateAircraftAsync();

            // Act
            using var response = await _client.DeleteAsync(
                $"/api/aircraft/{aircraft.AircraftId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();

            Assert.Empty(content);

            // Verify aircraft was removed from the database
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var exists = await context.Aircraft
                .AnyAsync(a => a.AircraftId == aircraft.AircraftId);

            Assert.False(exists);
        }

        [Fact]
        public async Task Delete_AssignedAircraft_ReturnsConflict()
        {
            // Arrange
            var aircraft = await CreateAircraftAsync();

            var flightPlan = await CreateFlightPlanAsync(
                aircraft.AircraftId);

            // Act
            using var response = await _client.DeleteAsync(
                $"/api/aircraft/{aircraft.AircraftId}");

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(409, problem.Status);
            Assert.Equal("Conflict", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));

            // Verify aircraft and assignment remain intact
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AeroPlanDbContext>();

            var persistedAircraft = await context.Aircraft
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    a => a.AircraftId == aircraft.AircraftId);

            var persistedFlightPlan = await context.FlightPlans
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    f => f.FlightPlanId == flightPlan.FlightPlanId);

            Assert.NotNull(persistedAircraft);
            Assert.NotNull(persistedFlightPlan);

            Assert.Equal(
                aircraft.AircraftId,
                persistedFlightPlan.AircraftId);
        }

        [Fact]
        public async Task Delete_MissingAircraft_ReturnsNotFound()
        {
            // Act
            using var response = await _client.DeleteAsync(
                $"/api/aircraft/{int.MaxValue}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(404, problem.Status);
            Assert.Equal("Not Found", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Delete_InvalidId_ReturnsBadRequest(int aircraftId)
        {
            // Act
            using var response = await _client.DeleteAsync(
                $"/api/aircraft/{aircraftId}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);
            Assert.Equal("Validation Error", problem.Title);
            Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }

        [Theory]
        [InlineData(101, 10)]
        [InlineData(10, 101)]
        public async Task Create_ExceedsMaximumLength_ReturnsBadRequest(
    int nameLength,
    int modelLength)
        {
            // Arrange
            var request = new CreateAircraftRequest
            {
                Name = new string('A', nameLength),
                Model = new string('B', modelLength),
                Status = AircraftStatus.Available
            };

            // Act
            using var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(400, problem.Status);
        }

        [Fact]
        public async Task GetById_Error_ReturnsProblemJsonContentType()
        {
            // Act
            using var response = await _client.GetAsync(
                $"/api/aircraft/{int.MaxValue}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            Assert.Equal(
                "application/problem+json",
                response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task GetById_Error_ReturnsProblemDetailsInstance()
        {
            // Arrange
            var path = $"/api/aircraft/{int.MaxValue}";

            // Act
            using var response = await _client.GetAsync(path);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(path, problem.Instance);
            Assert.True(problem.Extensions.ContainsKey("traceId"));
        }
    }

}