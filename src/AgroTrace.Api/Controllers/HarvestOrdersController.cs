using AgroTrace.Api.Contracts.HarvestsOrders;
using AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/v1/harvest-orders")]
[Produces("application/json")]
[EnableRateLimiting("default")]
[Authorize(Roles = "FieldSupervisor")]
public sealed class HarvestOrdersController : ControllerBase
{
    private readonly ISender _sender;

    public HarvestOrdersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("{id:guid}/collections")]
    [ProducesResponseType<RegisterHarvestCollectionResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegisterCollection(
        [FromRoute] Guid id,
        [FromBody] RegisterHarvestCollectionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new RegisterHarvestCollectionCommand
            {
                HarvestOrderId = id,
                OperatorId = request.OperatorId,
                QuantityCrates = request.QuantityCrates,
                WeightKilograms = request.WeightKilograms,
                DateCollection = request.DateCollection,
                TimeCollection = request.TimeCollection
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
