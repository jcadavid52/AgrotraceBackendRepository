using AgroTrace.Api.Contracts.CargoManifests;
using AgroTrace.Application.Features.CargoManifests.CreateCargoManifest;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/v1/cargo-manifests")]
[Produces("application/json")]
[EnableRateLimiting("default")]
[Authorize(Roles = "LogisticsSupervisor")]
public sealed class CargoManifestsController : ControllerBase
{
    private readonly ISender _sender;

    public CargoManifestsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<CreateCargoManifestResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCargoManifestRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateCargoManifestCommand
            {
                DateScheduledDeparture = request.DateScheduledDeparture,
                TimeScheduledDeparture = request.TimeScheduledDeparture,
                MinTemperatureCelsius = request.MinTemperatureCelsius,
                MaxTemperatureCelsius = request.MaxTemperatureCelsius,
                Observations = request.Observations,
                FarmId = request.FarmId,
                VehicleId = request.VehicleId,
                DriverId = request.DriverId,
                DestinationPlantId = request.DestinationPlantId,
                HarvestOrderIds = request.HarvestOrderIds
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
