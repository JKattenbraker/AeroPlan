using AeroPlan.Core.Enums;

namespace AeroPlan.Core.Models
{
    public class Aircraft
    {
        public int AircraftId { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public AircraftStatus Status { get; set; } = AircraftStatus.Available;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}