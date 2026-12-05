using AeroPlan.Core.Interfaces;
using AeroPlan.Core.Models;
using AeroPlan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AeroPlan.Infrastructure.Repositories
{
    public class AircraftRepository : IAircraftRepository
    {
        private readonly AeroPlanDbContext _context;
        public AircraftRepository(AeroPlanDbContext context)
        {
            _context = context;
        }

        public async Task<Aircraft> AddAsync(Aircraft aircraft)
        {
            await _context.Aircraft.AddAsync(aircraft);
            await _context.SaveChangesAsync();
            return aircraft;
        }

        public async Task DeleteAsync(int aircraftId)
        {
            var aircraft = await GetByIdAsync(aircraftId);
            if (aircraft == null)
            {
                return;
            }
            _context.Aircraft.Remove(aircraft);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Aircraft>> GetAllAsync()
        {
            return await _context.Aircraft
                .AsNoTracking()
                .OrderBy(aircraft=>aircraft.Name)
                .ToListAsync();
        }

        public async Task<Aircraft?> GetByIdAsync(int aircraftId)
        {
            return await _context.Aircraft
                .FindAsync(aircraftId);
        }

        public async Task<bool> IsAssignedToFlightPlanAsync(int aircraftId)
        {
            return await _context.FlightPlans.AnyAsync(fp => fp.AircraftId == aircraftId);
        }

        public async Task UpdateAsync(Aircraft aircraft)
        {
            if(_context.Entry(aircraft).State == EntityState.Detached)
            {
                throw new InvalidOperationException("The aircraft entity is not being tracked by the context.");
            }
            await _context.SaveChangesAsync();
        }
    }
}
