using AgroTrace.Application.Features.CargoManifests.CreateCargoManifest;

namespace AgroTrace.Tests.Builders;

public sealed class CreateCargoManifestCommandBuilder
{
    private DateOnly _dateScheduledDeparture = new(2026, 12, 25);
    private TimeOnly _timeScheduledDeparture = new(8, 0, 0);
    private decimal _minTemperatureCelsius = 2m;
    private decimal _maxTemperatureCelsius = 8m;
    private string? _observations = "Carga refrigerada";
    private Guid _farmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private int _vehicleId = 1;
    private int _driverId = 2;
    private int _destinationPlantId = 3;
    private IReadOnlyCollection<Guid> _harvestOrderIds = new[] { Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") };

    public CreateCargoManifestCommandBuilder WithDateScheduledDeparture(DateOnly value) { _dateScheduledDeparture = value; return this; }
    public CreateCargoManifestCommandBuilder WithTimeScheduledDeparture(TimeOnly value) { _timeScheduledDeparture = value; return this; }
    public CreateCargoManifestCommandBuilder WithMinTemperatureCelsius(decimal value) { _minTemperatureCelsius = value; return this; }
    public CreateCargoManifestCommandBuilder WithMaxTemperatureCelsius(decimal value) { _maxTemperatureCelsius = value; return this; }
    public CreateCargoManifestCommandBuilder WithObservations(string? value) { _observations = value; return this; }
    public CreateCargoManifestCommandBuilder WithFarmId(Guid value) { _farmId = value; return this; }
    public CreateCargoManifestCommandBuilder WithVehicleId(int value) { _vehicleId = value; return this; }
    public CreateCargoManifestCommandBuilder WithDriverId(int value) { _driverId = value; return this; }
    public CreateCargoManifestCommandBuilder WithDestinationPlantId(int value) { _destinationPlantId = value; return this; }
    public CreateCargoManifestCommandBuilder WithHarvestOrderIds(IReadOnlyCollection<Guid> value) { _harvestOrderIds = value; return this; }

    public CreateCargoManifestCommand Build() => new()
    {
        DateScheduledDeparture = _dateScheduledDeparture,
        TimeScheduledDeparture = _timeScheduledDeparture,
        MinTemperatureCelsius = _minTemperatureCelsius,
        MaxTemperatureCelsius = _maxTemperatureCelsius,
        Observations = _observations,
        FarmId = _farmId,
        VehicleId = _vehicleId,
        DriverId = _driverId,
        DestinationPlantId = _destinationPlantId,
        HarvestOrderIds = _harvestOrderIds
    };
}
