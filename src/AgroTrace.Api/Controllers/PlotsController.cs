using AgroTrace.Api.Contracts.ApplicationsFertilizers;
using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/v1/plots")]
[Produces("application/json")]
[EnableRateLimiting("default")]
[Authorize(Roles = "Agronomist")]
public sealed class PlotsController : ControllerBase
{
    private readonly ISender _sender;

    public PlotsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("{id:guid}/applications-fertilizers")]
    [ProducesResponseType<CreateApplicationFertilizerResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateApplicationFertilizer(
        [FromRoute] Guid id,
        [FromBody] CreateApplicationFertilizerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateApplicationFertilizerCommand
            {
                PlotId = id,
                FertilizerProductId = request.FertilizerProductId,
                Dose = request.Dose,
                DateApplyAt = request.DateApplyAt,
                TimeApplyAt = request.TimeApplyAt,
                Observation = request.Observation
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
