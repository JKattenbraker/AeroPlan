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
        public async Task GetByIdAsync_ExistingAircraft_ReturnsAircraft()
        {
            // Arrange
            var aircraft = CreateAircraft();
            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);
            // Act
            var result = await _service.GetByIdAsync(1);
            // Assert
            Assert.Same(aircraft, result);
            _repository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once()
            );
        }

        [Fact]
        public async Task GetByIdAsync_MissingAircraft_ThrowsNotFoundException()
        {
            // Arrange
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
            _repository.Verify(
                r => r.GetByIdAsync(99),
                Times.Once()
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetByIdAsync_InvalidId_ThrowsValidationException(int id)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.GetByIdAsync(id));
            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never()
            );
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAircraft()
        {
            // Arrange
            var aircraftList = new List<Aircraft>
            {
                CreateAircraft(),
            };
            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(aircraftList);
            // Act
            var result = await _service.GetAllAsync();
            // Assert
            var item = Assert.Single(result);
            Assert.Same(aircraftList[0], item);
            _repository.Verify(
                r => r.GetAllAsync(),
                Times.Once()
            );
        }

        [Fact]
        public async Task GetAllAsync_NoAircraft_ReturnsEmptyCollection()
        {
            // Arrange
            var aircraftList = Array.Empty<Aircraft>();
            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(aircraftList);
            // Act
            var result = await _service.GetAllAsync();
            // Assert
            Assert.Empty(result);
            _repository.Verify(
                r => r.GetAllAsync(),
                Times.Once()
            );
        }

        [Fact]
        public async Task CreateAsync_ValidAircraft_CreatesAircraft()
        {
            // Arrange
            _repository
                .Setup(r => r.AddAsync(It.IsAny<Aircraft>()))
                .ReturnsAsync((Aircraft a) =>
                {
                    a.AircraftId = 1;
                    return a;
                });
            // Act
            var before = DateTime.UtcNow;

            var result = await _service.CreateAsync("Training Aircraft", "Cessna 172", AircraftStatus.Available);

            // Assert
            Assert.Equal(1, result.AircraftId);
            Assert.Equal("Training Aircraft", result.Name);
            Assert.Equal("Cessna 172", result.Model);
            Assert.Equal(AircraftStatus.Available, result.Status);
            Assert.Equal(result.CreatedAt, result.UpdatedAt);
            Assert.InRange(result.CreatedAt, before, DateTime.UtcNow);
            Assert.Equal(DateTimeKind.Utc, result.CreatedAt.Kind);
            _repository.Verify(
                r => r.AddAsync(It.IsAny<Aircraft>()),
                Times.Once()
            );
        }

        [Fact]
        public async Task CreateAsync_TrimsNameAndModel()
        {
            // Arrange
            _repository
                .Setup(r => r.AddAsync(It.IsAny<Aircraft>()))
                .ReturnsAsync((Aircraft a) => a);

            // Act
            var result = await _service.CreateAsync("  Training Aircraft  ", "  Cessna 172  ", AircraftStatus.Available);

            // Assert
            Assert.Equal("Training Aircraft", result.Name);
            Assert.Equal("Cessna 172", result.Model);
            _repository.Verify(
                r => r.AddAsync(It.IsAny<Aircraft>()),
                Times.Once()
            );
        }

        [Theory]
        [InlineData("", "Cessna 172", AircraftStatus.Available)]
        [InlineData("Training Aircraft", "", AircraftStatus.Available)]
        [InlineData("Training Aircraft", "Cessna 172", (AircraftStatus)999)]
        public async Task CreateAsync_InvalidInput_DoesNotPersist(string name, string model, AircraftStatus status)
        {

            // Assert
            await Assert.ThrowsAsync<ValidationException>(
                async () => {
                    await _service.CreateAsync(name, model, status);
                });

            _repository
                .Verify(
                    r => r.AddAsync(It.IsAny<Aircraft>()),
                    Times.Never()
                );
        }
        [Fact]
        public async Task UpdateAsync_ValidInput_UpdatesAircraft()
        {
            // Arrange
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

            // Act
            var result = await _service.UpdateAsync(
                1,
                " Updated Aircraft ",
                " Piper PA-28 ",
                AircraftStatus.Unavailable
            );

            // Assert
            Assert.Same(aircraft, result);
            Assert.Equal(originalId, result.AircraftId);
            Assert.Equal("Updated Aircraft", result.Name);
            Assert.Equal("Piper PA-28", result.Model);
            Assert.Equal(AircraftStatus.Unavailable, result.Status);
            Assert.Equal(originalCreatedAt, result.CreatedAt);
            Assert.True(result.UpdatedAt > originalUpdatedAt);
            Assert.Equal(DateTimeKind.Utc, result.UpdatedAt.Kind);

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once()
            );

            _repository.Verify(
                r => r.UpdateAsync(aircraft),
                Times.Once()
            );
        }

        [Fact]
        public async Task UpdateAsync_MissingAircraft_ThrowsNotFoundException()
        {
            // Arrange
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.UpdateAsync(
                    99,
                    "Updated Aircraft",
                    "Piper PA-28",
                    AircraftStatus.Unavailable
                ));

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(99),
                Times.Once()
            );

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Aircraft>()),
                Times.Never()
            );
        }

        [Theory]
        [InlineData("", "Piper PA-28", AircraftStatus.Unavailable)]
        [InlineData("Updated Aircraft", "", AircraftStatus.Unavailable)]
        [InlineData("Updated Aircraft", "Piper PA-28", (AircraftStatus)999)]
        public async Task UpdateAsync_InvalidInput_DoesNotPersist(
            string name,
            string model,
            AircraftStatus status)
        {
            // Arrange
            var aircraft = CreateAircraft();

            var originalName = aircraft.Name;
            var originalModel = aircraft.Model;
            var originalStatus = aircraft.Status;
            var originalUpdatedAt = aircraft.UpdatedAt;

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.UpdateAsync(1, name, model, status));

            Assert.Equal(originalName, aircraft.Name);
            Assert.Equal(originalModel, aircraft.Model);
            Assert.Equal(originalStatus, aircraft.Status);
            Assert.Equal(originalUpdatedAt, aircraft.UpdatedAt);

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never()
            );

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Aircraft>()),
                Times.Never()
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task UpdateAsync_InvalidId_ThrowsValidationException(
            int aircraftId)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.UpdateAsync(
                    aircraftId,
                    "Updated Aircraft",
                    "Cessna 172",
                    AircraftStatus.Available
                ));

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never()
            );

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Aircraft>()),
                Times.Never()
            );
        }
        [Fact]
        public async Task DeleteAsync_UnassignedAircraft_DeletesAircraft()
        {
            // Arrange
            var aircraft = CreateAircraft();

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            _repository
                .Setup(r => r.IsAssignedToFlightPlanAsync(1))
                .ReturnsAsync(false);

            _repository
                .Setup(r => r.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            await _service.DeleteAsync(1);

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once()
            );

            _repository.Verify(
                r => r.IsAssignedToFlightPlanAsync(1),
                Times.Once()
            );

            _repository.Verify(
                r => r.DeleteAsync(1),
                Times.Once()
            );
        }
        [Fact]
        public async Task DeleteAsync_AssignedAircraft_ThrowsConflictException()
        {
            // Arrange
            var aircraft = CreateAircraft();

            _repository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(aircraft);

            _repository
                .Setup(r => r.IsAssignedToFlightPlanAsync(1))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.DeleteAsync(1));

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once()
            );

            _repository.Verify(
                r => r.IsAssignedToFlightPlanAsync(1),
                Times.Once()
            );

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never()
            );
        }
        [Fact]
        public async Task DeleteAsync_MissingAircraft_ThrowsNotFoundException()
        {
            // Arrange
            _repository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Aircraft?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.DeleteAsync(99));

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(99),
                Times.Once()
            );

            _repository.Verify(
                r => r.IsAssignedToFlightPlanAsync(It.IsAny<int>()),
                Times.Never()
            );

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never()
            );
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task DeleteAsync_InvalidId_ThrowsValidationException(
    int aircraftId)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.DeleteAsync(aircraftId));

            // Verify
            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never()
            );

            _repository.Verify(
                r => r.IsAssignedToFlightPlanAsync(It.IsAny<int>()),
                Times.Never()
            );

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never()
            );
        }
    }
}