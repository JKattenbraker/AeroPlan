using AeroPlan.Core.Enums;
using AeroPlan.Core.Models;

namespace AeroPlan.Core.Interfaces
{
    public interface IAircraftService
    {
        Task<Aircraft> GetByIdAsync(int aircraftId);
        Task<IEnumerable<Aircraft>> GetAllAsync();
        Task<Aircraft> CreateAsync(string name, string model, AircraftStatus status);
        Task<Aircraft> UpdateAsync(int aircraftId, string name, string model, AircraftStatus status);
        Task DeleteAsync(int aircraftId);

    }
}