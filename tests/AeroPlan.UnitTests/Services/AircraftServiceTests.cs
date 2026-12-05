using AeroPlan.Core.Enums;
using AeroPlan.Core.Exceptions;
using AeroPlan.Core.Interfaces;
using AeroPlan.Core.Models;
using AeroPlan.Core.Services;
using Moq;
using Xunit;

namespace AeroPlan.UnitTests.Services
{
    public class AircraftServiceTests
    {
        private readonly Mock<IAircraftRepository> _repository;
        private readonly AircraftService _service;

        public AircraftServiceTests()
        {
            _repository = new Mock<IAircraftRepository>();
            _service = new AircraftService(_repository.Object);
        }

        private static Aircraft CreateAircraft()
        {
            return new Aircraft
            {
                AircraftId = 1,
                Name = "Training Aircraft",
                Model = "Cessna 172",
                Status = AircraftStatus.Available,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAircraft()
        {
            var aircraft = new List<Aircraft>
            {
                CreateAircraft()
            };

            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(aircraft);

            var result = await _service.GetAllAsync();

            Assert.Single(result);

            _repository.Verify(
                r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_NoAircraft_ReturnsEmptyCollection()
        {
            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(Array.Empty<Aircraft>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingAircraft_ReturnsAircraft()
        {
            var aircraft = CreateAircraft();

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            var result = await _service.GetByIdAsync(1);

            Assert.Same(aircraft, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetByIdAsync_InvalidId_ThrowsValidationException(
            int aircraftId)
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.GetByIdAsync(aircraftId));

            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_MissingAircraft_ThrowsNotFoundException()
        {
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.GetByIdAsync(99));
        }

        [Fact]
        public async Task CreateAsync_ValidAircraft_CreatesAircraft()
        {
            _repository
                .Setup(r => r.AddAsync(It.IsAny<Aircraft>()))
                .ReturnsAsync((Aircraft aircraft) =>
                {
                    aircraft.AircraftId = 1;
                    return aircraft;
                });

            var before = DateTime.UtcNow;

            var result = await _service.CreateAsync(
                "Training Aircraft",
                "Cessna 172",
                AircraftStatus.Available);

            Assert.Equal(1, result.AircraftId);
            Assert.Equal("Training Aircraft", result.Name);
            Assert.Equal("Cessna 172", result.Model);
            Assert.Equal(AircraftStatus.Available, result.Status);

            Assert.InRange(
                result.CreatedAt, before, DateTime.UtcNow);

            Assert.Equal(result.CreatedAt, result.UpdatedAt);
            Assert.Equal(DateTimeKind.Utc, result.CreatedAt.Kind);

            _repository.Verify(
                r => r.AddAsync(It.IsAny<Aircraft>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateAsync_TrimsNameAndModel()
        {
            _repository
                .Setup(r => r.AddAsync(It.IsAny<Aircraft>()))
                .ReturnsAsync((Aircraft aircraft) => aircraft);

            var result = await _service.CreateAsync(
                " Training Aircraft ",
                " Cessna 172 ",
                AircraftStatus.Available);

            Assert.Equal("Training Aircraft", result.Name);
            Assert.Equal("Cessna 172", result.Model);
        }

        [Theory]
        [InlineData("", "Cessna 172", 0)]
        [InlineData("Training Aircraft", "", 0)]
        [InlineData("Training Aircraft", "Cessna 172", 99)]
        public async Task CreateAsync_InvalidInput_DoesNotPersist(
            string name,
            string model,
            int status)
        {
            await Assert.ThrowsAsync<ValidationException>(
                async () =>
                {
                    await _service.CreateAsync(
                        name,
                        model,
                        (AircraftStatus)status);
                });

            _repository.Verify(
                r => r.AddAsync(It.IsAny<Aircraft>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ValidAircraft_UpdatesAircraft()
        {
            var aircraft = CreateAircraft();

            var originalId = aircraft.AircraftId;
            var originalCreatedAt = aircraft.CreatedAt;
            var originalUpdatedAt = aircraft.UpdatedAt;

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            _repository
                .Setup(r => r.UpdateAsync(aircraft))
                .Returns(Task.CompletedTask);

            var result = await _service.UpdateAsync(
                1,
                " Updated Aircraft ",
                " Piper PA-28 ",
                AircraftStatus.Unavailable);

            Assert.Same(aircraft, result);
            Assert.Equal(originalId, result.AircraftId);
            Assert.Equal(originalCreatedAt, result.CreatedAt);

            Assert.Equal("Updated Aircraft", result.Name);
            Assert.Equal("Piper PA-28", result.Model);
            Assert.Equal(AircraftStatus.Unavailable, result.Status);

            Assert.True(result.UpdatedAt > originalUpdatedAt);
            Assert.Equal(DateTimeKind.Utc, result.UpdatedAt.Kind);

            _repository.Verify(
                r => r.UpdateAsync(aircraft),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_MissingAircraft_ThrowsNotFoundException()
        {
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.UpdateAsync(
                    99,
                    "Updated Aircraft",
                    "Cessna 172",
                    AircraftStatus.Available));

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Aircraft>()),
                Times.Never);
        }

        [Theory]
        [InlineData("", "Cessna 172", 0)]
        [InlineData("Updated Aircraft", "", 0)]
        [InlineData("Updated Aircraft", "Cessna 172", 99)]
        public async Task UpdateAsync_InvalidInput_DoesNotPersist(
            string name,
            string model,
            int status)
        {
            var aircraft = CreateAircraft();
            var originalName = aircraft.Name;
            var originalModel = aircraft.Model;
            var originalStatus = aircraft.Status;
            var originalUpdatedAt = aircraft.UpdatedAt;

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.UpdateAsync(
                    1,
                    name,
                    model,
                    (AircraftStatus)status));

            Assert.Equal(originalName, aircraft.Name);
            Assert.Equal(originalModel, aircraft.Model);
            Assert.Equal(originalStatus, aircraft.Status);
            Assert.Equal(originalUpdatedAt, aircraft.UpdatedAt);

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Aircraft>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_UnassignedAircraft_DeletesAircraft()
        {
            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(CreateAircraft());

            _repository
                .Setup(r => r.IsAssignedToFlightPlanAsync(1))
                .ReturnsAsync(false);

            _repository
                .Setup(r => r.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            await _service.DeleteAsync(1);

            _repository.Verify(
                r => r.DeleteAsync(1),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_AssignedAircraft_ThrowsConflictException()
        {
            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(CreateAircraft());

            _repository
                .Setup(r => r.IsAssignedToFlightPlanAsync(1))
                .ReturnsAsync(true);

            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.DeleteAsync(1));

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_MissingAircraft_ThrowsNotFoundException()
        {
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.DeleteAsync(99));

            _repository.Verify(
                r => r.IsAssignedToFlightPlanAsync(It.IsAny<int>()),
                Times.Never);

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task DeleteAsync_InvalidId_ThrowsValidationException(
            int aircraftId)
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.DeleteAsync(aircraftId));

            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never);

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never);
        }
    }
}