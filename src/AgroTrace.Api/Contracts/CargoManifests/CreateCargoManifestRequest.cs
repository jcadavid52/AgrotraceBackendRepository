namespace AgroTrace.Api.Contracts.CargoManifests;

public sealed record CreateCargoManifestRequest(
    DateOnly DateScheduledDeparture,
    TimeOnly TimeScheduledDeparture,
    decimal MinTemperatureCelsius,
    decimal MaxTemperatureCelsius,
    string? Observations,
    Guid FarmId,
    int VehicleId,
    int DriverId,
    int DestinationPlantId,
    IReadOnlyCollection<Guid> HarvestOrderIds);
