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
    public class AircraftControllerTests
        : IClassFixture<AircraftApiFactory>, IAsyncLifetime
    {
        private readonly AircraftApiFactory _factory;
        private readonly HttpClient _client;

        private readonly List<int> _createdAircraftIds = new();
        private readonly List<int> _createdFlightPlanIds = new();

        public AircraftControllerTests(
            AircraftApiFactory factory)
        {
            _factory = factory;

            _client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost"),
                    AllowAutoRedirect = false
                });
        }

        public async Task InitializeAsync()
        {
            await _factory.InitializeDatabaseAsync();
        }

        public async Task DisposeAsync()
        {
            try
            {
                if (_createdAircraftIds.Count == 0 &&
                    _createdFlightPlanIds.Count == 0)
                {
                    return;
                }

                using var scope =
                    _factory.Services.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AeroPlanDbContext>();

                // Remove flight plans before their aircraft.
                var plans = await context.FlightPlans
                    .Where(p => _createdFlightPlanIds
                        .Contains(p.FlightPlanId))
                    .ToListAsync();

                context.FlightPlans.RemoveRange(plans);

                await context.SaveChangesAsync();

                var aircraft = await context.Aircraft
                    .Where(a => _createdAircraftIds
                        .Contains(a.AircraftId))
                    .ToListAsync();

                context.Aircraft.RemoveRange(aircraft);

                await context.SaveChangesAsync();
            }
            finally
            {
                _client.Dispose();
            }
        }

        private async Task<AircraftResponse> CreateAircraftAsync()
        {
            var request = new CreateAircraftRequest
            {
                Name = $"Test Aircraft {Guid.NewGuid():N}",
                Model = "Cessna 172",
                Status = AircraftStatus.Available
            };

            var response = await _client.PostAsJsonAsync(
                "/api/aircraft", request);

            Assert.Equal(
                HttpStatusCode.Created, response.StatusCode);

            var aircraft = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(aircraft);

            _createdAircraftIds.Add(aircraft.AircraftId);

            return aircraft;
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndJsonCollection()
        {
            var response = await _client.GetAsync("/api/aircraft");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var aircraft = await response.Content
                .ReadFromJsonAsync<List<AircraftResponse>>();

            Assert.NotNull(aircraft);
        }

        [Fact]
        public async Task GetAll_IncludesCreatedAircraft()
        {
            var created = await CreateAircraftAsync();

            var aircraft = await _client.GetFromJsonAsync<
                List<AircraftResponse>>("/api/aircraft");

            Assert.NotNull(aircraft);

            Assert.Contains(
                aircraft,
                a => a.AircraftId == created.AircraftId);
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreatedAndLocation()
        {
            var request = new CreateAircraftRequest
            {
                Name = $"Created Aircraft {Guid.NewGuid():N}",
                Model = "Cessna 172",
                Status = AircraftStatus.Available
            };

            var response = await _client.PostAsJsonAsync(
                "/api/aircraft", request);

            Assert.Equal(
                HttpStatusCode.Created, response.StatusCode);

            var aircraft = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(aircraft);

            _createdAircraftIds.Add(aircraft.AircraftId);

            Assert.True(aircraft.AircraftId > 0);
            Assert.Equal(request.Name, aircraft.Name);
            Assert.Equal(request.Model, aircraft.Model);
            Assert.Equal(request.Status.Value, aircraft.Status);

            Assert.Equal(DateTimeKind.Utc, aircraft.CreatedAt.Kind);
            Assert.Equal(aircraft.CreatedAt, aircraft.UpdatedAt);

            Assert.NotNull(response.Headers.Location);

            Assert.EndsWith(
                $"/api/aircraft/{aircraft.AircraftId}",
                response.Headers.Location.ToString(),
                StringComparison.OrdinalIgnoreCase);

            var retrieved = await _client.GetAsync(
                response.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, retrieved.StatusCode);

            var retrievedAircraft = await retrieved.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(retrievedAircraft);

            Assert.Equal(
                aircraft.AircraftId,
                retrievedAircraft.AircraftId);
        }

        [Fact]
        public async Task GetById_ExistingAircraft_ReturnsAircraft()
        {
            var created = await CreateAircraftAsync();

            var response = await _client.GetAsync(
                $"/api/aircraft/{created.AircraftId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var aircraft = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(aircraft);
            Assert.Equal(created.AircraftId, aircraft.AircraftId);
            Assert.Equal(created.Name, aircraft.Name);
            Assert.Equal(created.Model, aircraft.Model);
            Assert.Equal(created.Status, aircraft.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetById_InvalidId_ReturnsBadRequest(
            int aircraftId)
        {
            var response = await _client.GetAsync(
                $"/api/aircraft/{aircraftId}");

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }

        [Fact]
        public async Task GetById_MissingAircraft_ReturnsNotFound()
        {
            var response = await _client.GetAsync(
                "/api/aircraft/2147483647");

            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(404, problem.Status);
        }

        [Theory]
        [InlineData("", "Cessna 172", 0)]
        [InlineData("Training Aircraft", "", 0)]
        [InlineData("Training Aircraft", "Cessna 172", 99)]
        [InlineData("Training Aircraft", "Cessna 172", null)]
        public async Task Create_InvalidRequest_ReturnsBadRequest(
            string name,
            string model,
            int? status)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                new { name, model, status });

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }

        [Fact]
        public async Task Create_NameTooLong_ReturnsBadRequest()
        {
            var response = await _client.PostAsJsonAsync(
                "/api/aircraft",
                new
                {
                    name = new string('A', 101),
                    model = "Cessna 172",
                    status = 0
                });

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }

        [Fact]
        public async Task Update_ExistingAircraft_ReturnsUpdatedAircraft()
        {
            var created = await CreateAircraftAsync();

            var request = new UpdateAircraftRequest
            {
                Name = "Updated Test Aircraft",
                Model = "Piper PA-28",
                Status = AircraftStatus.Unavailable
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{created.AircraftId}",
                request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var updated = await response.Content
                .ReadFromJsonAsync<AircraftResponse>();

            Assert.NotNull(updated);

            Assert.Equal(created.AircraftId, updated.AircraftId);
            Assert.Equal(created.CreatedAt, updated.CreatedAt);
            Assert.Equal(request.Name, updated.Name);
            Assert.Equal(request.Model, updated.Model);
            Assert.Equal(AircraftStatus.Unavailable, updated.Status);

            Assert.True(updated.UpdatedAt >= created.UpdatedAt);

            var persisted = await _client.GetFromJsonAsync<
                AircraftResponse>(
                $"/api/aircraft/{created.AircraftId}");

            Assert.NotNull(persisted);
            Assert.Equal(updated.Name, persisted.Name);
            Assert.Equal(updated.Model, persisted.Model);
            Assert.Equal(updated.Status, persisted.Status);
        }

        [Fact]
        public async Task Update_MissingAircraft_ReturnsNotFound()
        {
            var request = new UpdateAircraftRequest
            {
                Name = "Missing Aircraft",
                Model = "Cessna 172",
                Status = AircraftStatus.Available
            };

            var response = await _client.PutAsJsonAsync(
                "/api/aircraft/2147483647",
                request);

            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }

        [Fact]
        public async Task Update_InvalidStatus_ReturnsBadRequest()
        {
            var created = await CreateAircraftAsync();

            var response = await _client.PutAsJsonAsync(
                $"/api/aircraft/{created.AircraftId}",
                new
                {
                    name = "Invalid Update",
                    model = "Cessna 172",
                    status = 99
                });

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);

            var aircraft = await _client.GetFromJsonAsync<
                AircraftResponse>(
                $"/api/aircraft/{created.AircraftId}");

            Assert.NotNull(aircraft);
            Assert.Equal(created.Name, aircraft.Name);
            Assert.Equal(created.Status, aircraft.Status);
        }

        [Fact]
        public async Task Delete_UnassignedAircraft_ReturnsNoContent()
        {
            var created = await CreateAircraftAsync();

            var response = await _client.DeleteAsync(
                $"/api/aircraft/{created.AircraftId}");

            Assert.Equal(
                HttpStatusCode.NoContent,
                response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();

            Assert.Empty(body);

            var retrieved = await _client.GetAsync(
                $"/api/aircraft/{created.AircraftId}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                retrieved.StatusCode);
        }

        [Fact]
        public async Task Delete_MissingAircraft_ReturnsNotFound()
        {
            var response = await _client.DeleteAsync(
                "/api/aircraft/2147483647");

            Assert.Equal(
                HttpStatusCode.NotFound,
                response.StatusCode);
        }

        [Fact]
        public async Task Delete_AssignedAircraft_ReturnsConflict()
        {
            var aircraft = await CreateAircraftAsync();

            using (var scope = _factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<AeroPlanDbContext>();

                var flightPlan = new FlightPlan
                {
                    AircraftId = aircraft.AircraftId,
                    Name = $"Test Flight Plan {Guid.NewGuid():N}",
                    Status = FlightPlanStatus.Draft,
                    Revision = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                context.FlightPlans.Add(flightPlan);

                await context.SaveChangesAsync();

                _createdFlightPlanIds.Add(
                    flightPlan.FlightPlanId);
            }

            var response = await _client.DeleteAsync(
                $"/api/aircraft/{aircraft.AircraftId}");

            Assert.Equal(
                HttpStatusCode.Conflict,
                response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal(409, problem.Status);

            var retrieved = await _client.GetAsync(
                $"/api/aircraft/{aircraft.AircraftId}");

            Assert.Equal(HttpStatusCode.OK, retrieved.StatusCode);
        }
    }
}