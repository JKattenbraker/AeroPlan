using AeroPlan.API.Mappings;
using AeroPlan.API.DTOs.Aircraft;
using AeroPlan.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AeroPlan.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AircraftController : ControllerBase
    {
        private readonly IAircraftService _aircraftService;

        public AircraftController(IAircraftService aircraftService)
        {
            _aircraftService = aircraftService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AircraftResponse>>> GetAllAsync()
        {
            var aircraft = await _aircraftService.GetAllAsync();

            var responses = aircraft
                .Select(a => a.ToResponse())
                .ToList();

            return Ok(responses);
        }

        [HttpGet("{aircraftId:int}")]
        [ActionName(nameof(GetByIdAsync))]
        public async Task<ActionResult<AircraftResponse>> GetByIdAsync(
            [FromRoute] int aircraftId)
        {
            var aircraft =
                await _aircraftService.GetByIdAsync(aircraftId);

            return Ok(aircraft.ToResponse());
        }

        [HttpPost]
        public async Task<ActionResult<AircraftResponse>> CreateAsync(
            [FromBody] CreateAircraftRequest request)
        {
            var aircraft = await _aircraftService.CreateAsync(
                request.Name,
                request.Model,
                request.Status!.Value);

            return CreatedAtAction(
                nameof(GetByIdAsync),
                new { aircraftId = aircraft.AircraftId },
                aircraft.ToResponse());
        }

        [HttpPut("{aircraftId:int}")]
        public async Task<ActionResult<AircraftResponse>> UpdateAsync(
            [FromRoute] int aircraftId,
            [FromBody] UpdateAircraftRequest request)
        {
            var aircraft = await _aircraftService.UpdateAsync(
                aircraftId,
                request.Name,
                request.Model,
                request.Status!.Value);

            return Ok(aircraft.ToResponse());
        }

        [HttpDelete("{aircraftId:int}")]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute] int aircraftId)
        {
            await _aircraftService.DeleteAsync(aircraftId);

            return NoContent();
        }
    }
}