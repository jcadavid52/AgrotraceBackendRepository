using AgroTrace.Application.Ports.In;
using AgroTrace.Domain.Aggregates.CargoManifests;

namespace AgroTrace.Application.Features.CargoManifests.CreateCargoManifest
{
    public sealed record CreateCargoManifestResult(
        Guid Id,
        string Code,
        DateTimeOffset ScheduledDeparture,
        CargoManifestStatus Status,
        CargoManifestColdChainStatus ColdChainStatus,
        decimal TotalShippedWeight,
        int TotalShippedCrates,
        decimal MinTemperatureCelsius,
        decimal MaxTemperatureCelsius,
        Guid FarmId,
        int VehicleId,
        int DriverId,
        int DestinationPlantId,
        IReadOnlyCollection<Guid> HarvestOrderIds);

    public sealed class CreateCargoManifestCommand : ICommand<CreateCargoManifestResult>
    {
        public DateOnly DateScheduledDeparture { get; init; }
        public TimeOnly TimeScheduledDeparture { get; init; }
        public decimal MinTemperatureCelsius { get; init; }
        public decimal MaxTemperatureCelsius { get; init; }
        public string? Observations { get; init; }
        public Guid FarmId { get; init; }
        public int VehicleId { get; init; }
        public int DriverId { get; init; }
        public int DestinationPlantId { get; init; }
        public IReadOnlyCollection<Guid> HarvestOrderIds { get; init; } = Array.Empty<Guid>();
    }
}
