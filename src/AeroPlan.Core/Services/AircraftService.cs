

using AeroPlan.Core.Enums;
using AeroPlan.Core.Exceptions;
using AeroPlan.Core.Interfaces;
using AeroPlan.Core.Models;
using AeroPlan.Core.Validators;

namespace AeroPlan.Core.Services
{
    public class AircraftService : IAircraftService
    {
        private readonly IAircraftRepository _repository;

        public AircraftService(IAircraftRepository repository)
        {
            _repository = repository;
        }
        public Task<Aircraft> CreateAsync(string name, string model, AircraftStatus status)
        {
            AircraftValidator.ValidateName(name);
            AircraftValidator.ValidateModel(model);
            AircraftValidator.ValidateStatus(status);
            var now = DateTime.UtcNow;
            var aircraft = new Aircraft{
                Name = name.Trim(),
                Model = model.Trim(),
                Status = status,
                CreatedAt = now,
                UpdatedAt = now
            };
            return _repository.AddAsync(aircraft);
        }

        public async Task DeleteAsync(int aircraftId)
        {
            await GetByIdAsync(aircraftId);
            var isAssigned = await _repository.IsAssignedToFlightPlanAsync(aircraftId);
            if (isAssigned)
            {
                throw new ConflictException($"Cannot delete aircraft {aircraftId} that is assigned to a flight plan.");
            }
            await _repository.DeleteAsync(aircraftId);
        }

        public Task<IEnumerable<Aircraft>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public async Task<Aircraft> GetByIdAsync(int aircraftId)
        {
            if (aircraftId <= 0)
            {
                throw new ValidationException("Aircraft ID must be greater than zero.");
            }
            var a = await _repository.GetByIdAsync(aircraftId);
            if (a == null)
            {
                throw new NotFoundException($"Aircraft with ID {aircraftId} does not exist.");
            }
            return a;
        }

        public async Task<Aircraft> UpdateAsync(int aircraftId, string name, string model, AircraftStatus status)
        {
            AircraftValidator.ValidateName(name);
            AircraftValidator.ValidateModel(model);
            AircraftValidator.ValidateStatus(status);
            var aircraft = await GetByIdAsync(aircraftId);
            aircraft.Name = name.Trim();
            aircraft.Model = model.Trim();
            aircraft.Status = status;
            aircraft.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(aircraft);
            return aircraft;
        }
    }
}