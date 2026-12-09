using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.Plots.CreatePlot;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[EnableRateLimiting("default")]
[Authorize(Roles = "Agronomist")]
public sealed class FarmsController : ControllerBase
{
    private readonly ISender _sender;

    public FarmsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<CreateFarmResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateFarmRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateFarmCommand
            {
                Name = request.Name,
                Code = request.Code,
                Location = request.Location is null
                    ? null!
                    : new FarmLocationDto(
                        request.Location.Latitude,
                        request.Location.Longitude,
                        request.Location.Altitude,
                        request.Location.Description)
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost]
    [Route("{farmId:guid}/plots")]
    [ProducesResponseType<CreatePlotResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePlot(
        [FromRoute] Guid farmId,
        [FromBody] CreatePlotRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreatePlotCommand
            {
                FarmId = farmId,
                Code = request.Code,
                CropVarietyId = request.CropVarietyId,
                Hectares = request.Hectares
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
