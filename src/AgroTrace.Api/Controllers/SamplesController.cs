using AgroTrace.Api.Contracts.Samples;
using AgroTrace.Application.Features.Samples.CreateSampleItem;
using AgroTrace.Application.Features.Samples.GetSampleItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

// SAMPLE: controlador de ejemplo. Eliminar este archivo cuando no se necesite.
namespace AgroTrace.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[EnableRateLimiting("default")]
public sealed class SamplesController : ControllerBase
{
    private readonly ISender _sender;

    public SamplesController(ISender sender) => _sender = sender;

    [HttpPost]
    [ProducesResponseType<CreateSampleItemResult>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateSampleItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateSampleItemCommand { Name = request.Name },
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("{id:guid}", Name = "GetSampleItem")]
    [ProducesResponseType<GetSampleItemResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSampleItemQuery { Id = id }, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }
}
