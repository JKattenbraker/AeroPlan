using AeroPlan.Core.Enums;

namespace AeroPlan.API.DTOs.Aircraft
{
    public class AircraftResponse
    {
        public int AircraftId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Model { get; init; } = string.Empty;
        public AircraftStatus Status { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}