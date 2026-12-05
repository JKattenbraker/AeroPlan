using AeroPlan.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace AeroPlan.API.DTOs.Aircraft
{
    public class CreateAircraftRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Model { get; set; } = string.Empty;

        [Required]
        public AircraftStatus? Status { get; set; }
    }
}