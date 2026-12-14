using AgroTrace.Api.Contracts.ApplicationsFertilizers;
using AgroTrace.Api.Contracts.HarvestsOrders;
using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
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

    [HttpPost("{id:guid}/harvest-orders")]
    [ProducesResponseType<CreateHarvestOrderResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateHarvestOrder(
        [FromRoute] Guid id,
        [FromBody] CreateHarvestOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateHarvestOrderCommand
            {
                PlotId = id,
                GangId = request.GangId,
                DateStart = request.DateStart,
                TimeStart = request.TimeStart,
                EstimatedGoalKilograms = request.EstimatedGoalKilograms,
                Observations = request.Observations,
                CutType = request.CutType
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
