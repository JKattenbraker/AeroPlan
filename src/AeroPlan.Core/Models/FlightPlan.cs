using AeroPlan.Core.Enums;

namespace AeroPlan.Core.Models
{
    public class FlightPlan
    {
        public int FlightPlanId { get; set; }
        public int? AircraftId { get; set; }
        public string Name { get; set; } = string.Empty;
        public FlightPlanStatus Status { get; set; } = FlightPlanStatus.Draft;
        public int Revision { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Aircraft? Aircraft { get; set; }
    }
}