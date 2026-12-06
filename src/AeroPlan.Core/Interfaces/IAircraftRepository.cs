
using AeroPlan.Core.Models;

namespace AeroPlan.Core.Interfaces
{
    public interface IAircraftRepository
    {
        Task<IEnumerable<Aircraft>> GetAllAsync();
        Task<Aircraft?> GetByIdAsync(int aircraftId);
        Task<Aircraft> AddAsync(Aircraft aircraft);
        Task UpdateAsync(Aircraft aircraft);
        Task DeleteAsync(int aircraftId);
        Task<bool> IsAssignedToFlightPlanAsync(int aircraftId);
    }
}