using AgroTrace.Application.Ports.In;

namespace AgroTrace.Application.Features.Farms.CreateFarm;

public sealed record CreateFarmResult(
    Guid Id,
    string Name,
    string Code,
    FarmLocationDto Location);

public sealed class CreateFarmCommand : ICommand<CreateFarmResult>
{
    public string Name { get; init; } = string.Empty;

    public string Code { get; init; } = string.Empty;

    public FarmLocationDto Location { get; init; } = default!;
}
