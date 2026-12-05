using AeroPlan.API.DTOs.Aircraft;
using AeroPlan.Core.Models;


namespace AeroPlan.API.Mappings
{
    public static class AircraftMapper
    {
        public static AircraftResponse ToResponse(this Aircraft aircraft)
        {
            return new AircraftResponse
            {
                AircraftId = aircraft.AircraftId,
                Name = aircraft.Name,
                Model = aircraft.Model,
                Status = aircraft.Status,
                CreatedAt = DateTime.SpecifyKind(aircraft.CreatedAt, DateTimeKind.Utc),
                UpdatedAt = DateTime.SpecifyKind(aircraft.UpdatedAt, DateTimeKind.Utc)
            };
        }
    }
}