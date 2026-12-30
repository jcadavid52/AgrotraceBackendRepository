using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.CargoManifests.Events;
using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class CargoManifestTests
{
    private static readonly Guid FarmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private const int VehicleId = 10;
    private const int DriverId = 20;
    private const int DestinationPlantId = 30;
    private static readonly Guid[] HarvestOrderIds = [Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")];

    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly FixedBusinessTimeZone _tz = new("America/Bogota");

    private CargoManifest CreateManifest(
        DateOnly? date = null,
        TimeOnly? time = null,
        decimal totalWeight = 1000m,
        int totalCrates = 20,
        decimal minTemp = 2m,
        decimal maxTemp = 8m,
        string? observations = "Obs",
        IReadOnlyCollection<Guid>? harvestOrderIds = null)
    {
        return CargoManifest.Create(
            date ?? new DateOnly(2026, 12, 25),
            time ?? new TimeOnly(8, 0, 0),
            totalWeight,
            totalCrates,
            minTemp,
            maxTemp,
            observations,
            FarmId,
            VehicleId,
            DriverId,
            DestinationPlantId,
            harvestOrderIds ?? HarvestOrderIds,
            _tz,
            _clock,
            "corr-1");
    }

    [Fact]
    public void Create_ValidData_RaisesCreatedEventAndSetsFields()
    {
        var manifest = CreateManifest();

        manifest.Id.ShouldNotBe(Guid.Empty);
        manifest.Code.Value.ShouldStartWith("MAN-");
        manifest.ScheduledDeparture.ShouldBe(_tz.ToDateTimeOffset(new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0)));
        manifest.TotalShippedWeight.ShouldBe(1000m);
        manifest.TotalShippedCrates.ShouldBe(20);
        manifest.Status.ShouldBe(CargoManifestStatus.InProgress);
        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        manifest.TemperatureRange.MinCelsius.ShouldBe(2m);
        manifest.TemperatureRange.MaxCelsius.ShouldBe(8m);
        manifest.Observations.ShouldBe("Obs");
        manifest.FarmId.ShouldBe(FarmId);
        manifest.VehicleId.ShouldBe(VehicleId);
        manifest.DriverId.ShouldBe(DriverId);
        manifest.DestinationPlantId.ShouldBe(DestinationPlantId);
        manifest.HarvestOrderIds.ShouldBe(HarvestOrderIds);

        var evt = manifest.DomainEvents.Single().ShouldBeOfType<CreatedCargoManifestEvent>();
        evt.AggregateId.ShouldBe(manifest.Id);
        evt.CorrelationId.ShouldBe("corr-1");
        evt.OccurredAt.ShouldBe(_clock.UtcNow);
        evt.Code.ShouldBe(manifest.Code.Value);
        evt.ScheduledDeparture.ShouldBe(manifest.ScheduledDeparture);
        evt.FarmId.ShouldBe(FarmId);
        evt.VehicleId.ShouldBe(VehicleId);
        evt.DriverId.ShouldBe(DriverId);
        evt.DestinationPlantId.ShouldBe(DestinationPlantId);
        evt.TotalShippedWeight.ShouldBe(1000m);
        evt.TotalShippedCrates.ShouldBe(20);
        evt.Status.ShouldBe(CargoManifestStatus.InProgress);
        evt.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        evt.MinTemperatureCelsius.ShouldBe(2m);
        evt.MaxTemperatureCelsius.ShouldBe(8m);
    }

    [Fact]
    public void Create_DefaultDate_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(date: default(DateOnly)));
        ex.Code.ShouldBe("DATE_SCHEDULEDDEPARTURE_REQUIRED");
    }

    [Fact]
    public void Create_DefaultTime_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(time: default(TimeOnly)));
        ex.Code.ShouldBe("TIME_SCHEDULEDDEPARTURE_REQUIRED");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_InvalidTotalWeight_Throws(decimal weight)
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(totalWeight: weight));
        ex.Code.ShouldBe("CARGO_MANIFEST_TOTAL_SHIPPED_WEIGHT_INVALID");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_InvalidTotalCrates_Throws(int crates)
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(totalCrates: crates));
        ex.Code.ShouldBe("CARGO_MANIFEST_TOTAL_SHIPPED_CRATES_INVALID");
    }

    [Fact]
    public void Create_EmptyFarmId_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() =>
            CargoManifest.Create(new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0), 100m, 10, 2m, 8m, null,
                Guid.Empty, VehicleId, DriverId, DestinationPlantId, HarvestOrderIds, _tz, _clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_FARM_REQUIRED");
    }

    [Fact]
    public void Create_InvalidVehicleId_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() =>
            CargoManifest.Create(new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0), 100m, 10, 2m, 8m, null,
                FarmId, 0, DriverId, DestinationPlantId, HarvestOrderIds, _tz, _clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_VEHICLE_REQUIRED");
    }

    [Fact]
    public void Create_InvalidDriverId_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() =>
            CargoManifest.Create(new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0), 100m, 10, 2m, 8m, null,
                FarmId, VehicleId, 0, DestinationPlantId, HarvestOrderIds, _tz, _clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_DRIVER_REQUIRED");
    }

    [Fact]
    public void Create_InvalidDestinationPlantId_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() =>
            CargoManifest.Create(new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0), 100m, 10, 2m, 8m, null,
                FarmId, VehicleId, DriverId, 0, HarvestOrderIds, _tz, _clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_DESTINATION_PLANT_REQUIRED");
    }

    [Fact]
    public void Create_EmptyHarvestOrderIds_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(harvestOrderIds: Array.Empty<Guid>()));
        ex.Code.ShouldBe("CARGO_MANIFEST_HARVEST_ORDERS_REQUIRED");
    }

    [Fact]
    public void Create_HarvestOrderIdsContainingEmpty_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(harvestOrderIds: new[] { Guid.Empty }));
        ex.Code.ShouldBe("CARGO_MANIFEST_HARVEST_ORDER_ID_INVALID");
    }

    [Fact]
    public void Create_DuplicateHarvestOrderIds_Throws()
    {
        var id = Guid.NewGuid();
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(harvestOrderIds: new[] { id, id }));
        ex.Code.ShouldBe("CARGO_MANIFEST_HARVEST_ORDERS_DUPLICATED");
    }

    [Fact]
    public void Create_InvalidTemperatureRange_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(minTemp: 8m, maxTemp: 2m));
        ex.Code.ShouldBe("CARGO_MANIFEST_TEMPERATURE_RANGE_INVALID");
    }

    [Fact]
    public void Create_TemperatureOutOfBounds_Throws()
    {
        var ex = Should.Throw<BusinessRuleException>(() => CreateManifest(minTemp: -1m, maxTemp: 5m));
        ex.Code.ShouldBe("CARGO_MANIFEST_TEMPERATURE_RANGE_OUT_OF_BOUNDS");
    }

    [Fact]
    public void Create_TrimsObservations_AndNullWhenWhitespace()
    {
        var manifest = CreateManifest(observations: "  hola  ");
        manifest.Observations.ShouldBe("hola");

        var manifest2 = CargoManifest.Create(
            new DateOnly(2026, 12, 25), new TimeOnly(8, 0, 0), 100m, 10, 2m, 8m, "   ",
            FarmId, VehicleId, DriverId, DestinationPlantId, HarvestOrderIds, _tz, _clock, null);
        manifest2.Observations.ShouldBeNull();
    }

    [Fact]
    public void MarkAsDelivered_FromInProgress_SetsStatusAndRaisesEvent()
    {
        var manifest = CreateManifest();
        manifest.ClearDomainEvents();

        manifest.MarkAsDelivered(_clock, "corr-deliver");

        manifest.Status.ShouldBe(CargoManifestStatus.Delivered);
        var evt = manifest.DomainEvents.Single().ShouldBeOfType<CargoManifestDeliveredEvent>();
        evt.AggregateId.ShouldBe(manifest.Id);
        evt.CorrelationId.ShouldBe("corr-deliver");
    }

    [Fact]
    public void MarkAsDelivered_WhenAlreadyDelivered_Throws()
    {
        var manifest = CreateManifest();
        manifest.MarkAsDelivered(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() => manifest.MarkAsDelivered(_clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_ALREADY_DELIVERED");
    }

    [Fact]
    public void MarkAsDelivered_WhenCancelled_Throws()
    {
        var manifest = CreateManifest();
        manifest.Cancel(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() => manifest.MarkAsDelivered(_clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_CANCELLED");
    }

    [Fact]
    public void Cancel_FromInProgress_SetsStatusAndRaisesEvent()
    {
        var manifest = CreateManifest();
        manifest.ClearDomainEvents();

        manifest.Cancel(_clock, "corr-cancel");

        manifest.Status.ShouldBe(CargoManifestStatus.Cancelled);
        var evt = manifest.DomainEvents.Single().ShouldBeOfType<CargoManifestCancelledEvent>();
        evt.AggregateId.ShouldBe(manifest.Id);
        evt.CorrelationId.ShouldBe("corr-cancel");
    }

    [Fact]
    public void Cancel_WhenDelivered_Throws()
    {
        var manifest = CreateManifest();
        manifest.MarkAsDelivered(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() => manifest.Cancel(_clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_DELIVERED_CANNOT_CANCEL");
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_Throws()
    {
        var manifest = CreateManifest();
        manifest.Cancel(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() => manifest.Cancel(_clock, null));
        ex.Code.ShouldBe("CARGO_MANIFEST_ALREADY_CANCELLED");
    }

    [Fact]
    public void ColdChainTransitions_RespectCancelledState()
    {
        var manifest = CreateManifest();
        manifest.MarkColdChainAsAlert(10m, _clock.UtcNow, "sensor-1", _clock, "corr-1");
        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Alert);
        manifest.MarkColdChainAsStable();
        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);

        manifest.Cancel(_clock, null);
        var ex = Should.Throw<BusinessRuleException>(() =>
            manifest.MarkColdChainAsAlert(10m, _clock.UtcNow, "sensor-1", _clock, "corr-1"));
        ex.Code.ShouldBe("CARGO_MANIFEST_CANCELLED");
    }

    [Fact]
    public void RegisterTelemetry_ValidReadingInsideRange_AddsTelemetryAndKeepsStable()
    {
        var manifest = CreateManifest(minTemp: 2m, maxTemp: 8m);
        manifest.ClearDomainEvents();
        var timeInfo = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        var telemetry = manifest.RegisterTelemetry(
            5m,
            70m,
            timeInfo,
            "sensor-1",
            new[] { CropVarietyType.Hass },
            _clock,
            "corr-telemetry");

        manifest.Telemetries.Count.ShouldBe(1);
        manifest.Telemetries.Single().ShouldBe(telemetry);
        telemetry.TemperatureCelsius.ShouldBe(5m);
        telemetry.RelativeHumidity.ShouldBe(70m);
        telemetry.TimeInfo.ShouldBe(timeInfo);
        telemetry.SensorId.ShouldBe("sensor-1");
        telemetry.CargoManifestId.ShouldBe(manifest.Id);
        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        manifest.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void RegisterTelemetry_TemperatureOutsideManifestRange_RaisesAlertEventOnce()
    {
        var manifest = CreateManifest(minTemp: 2m, maxTemp: 8m);
        manifest.ClearDomainEvents();
        var timeInfo = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        manifest.RegisterTelemetry(9m, 70m, timeInfo, "sensor-1", new[] { CropVarietyType.Hass }, _clock, "corr-telemetry");

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Alert);
        var evt = manifest.DomainEvents.Single().ShouldBeOfType<CargoManifestColdChainAlertedEvent>();
        evt.AggregateId.ShouldBe(manifest.Id);
        evt.CorrelationId.ShouldBe("corr-telemetry");
        evt.TemperatureCelsius.ShouldBe(9m);
        evt.DetectedAt.ShouldBe(timeInfo);
        evt.SensorId.ShouldBe("sensor-1");

        manifest.RegisterTelemetry(10m, 70m, timeInfo.AddMinutes(1), "sensor-1", new[] { CropVarietyType.Hass }, _clock, "corr-telemetry");
        manifest.DomainEvents.OfType<CargoManifestColdChainAlertedEvent>().Count().ShouldBe(1);
        manifest.Telemetries.Count.ShouldBe(2);
    }

    [Fact]
    public void RegisterTelemetry_EmptyVarietyTypes_Throws()
    {
        var manifest = CreateManifest();
        var ex = Should.Throw<BusinessRuleException>(() =>
            manifest.RegisterTelemetry(5m, 70m, _clock.UtcNow, "sensor-1", Array.Empty<CropVarietyType>(), _clock, null));

        ex.Code.ShouldBe("CARGO_MANIFEST_VARIETIES_REQUIRED");
        manifest.Telemetries.ShouldBeEmpty();
    }

    [Fact]
    public void RegisterTelemetry_WhenCancelled_Throws()
    {
        var manifest = CreateManifest();
        manifest.Cancel(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() =>
            manifest.RegisterTelemetry(5m, 70m, _clock.UtcNow, "sensor-1", new[] { CropVarietyType.Hass }, _clock, null));

        ex.Code.ShouldBe("CARGO_MANIFEST_CANCELLED");
    }

    [Fact]
    public void RegisterTelemetry_WhenDelivered_Throws()
    {
        var manifest = CreateManifest();
        manifest.MarkAsDelivered(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() =>
            manifest.RegisterTelemetry(5m, 70m, _clock.UtcNow, "sensor-1", new[] { CropVarietyType.Hass }, _clock, null));

        ex.Code.ShouldBe("CARGO_MANIFEST_DELIVERED_CANNOT_REGISTER_TELEMETRY");
    }

    [Fact]
    public void RegisterTelemetry_HassSustainedOutOfRangeForMoreThanFiveMinutes_RaisesAlert()
    {
        var manifest = CreateManifest(minTemp: 0m, maxTemp: 9m);
        manifest.ClearDomainEvents();
        var t0 = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        manifest.RegisterTelemetry(3m, 70m, t0, "sensor-1", new[] { CropVarietyType.Hass }, _clock, "corr-1");
        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(5), "sensor-1", new[] { CropVarietyType.Hass }, _clock, "corr-1");

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        manifest.DomainEvents.ShouldBeEmpty();

        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(5).AddSeconds(1), "sensor-1", new[] { CropVarietyType.Hass }, _clock, "corr-1");

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Alert);
        var evt = manifest.DomainEvents.Single().ShouldBeOfType<CargoManifestColdChainAlertedEvent>();
        evt.DetectedAt.ShouldBe(t0.AddMinutes(5).AddSeconds(1));
        evt.TemperatureCelsius.ShouldBe(3m);
    }

    [Fact]
    public void RegisterTelemetry_GulupaWithinOwnRange_DoesNotAlertForHassOnlyRule()
    {
        var manifest = CreateManifest(minTemp: 0m, maxTemp: 9m);
        manifest.ClearDomainEvents();
        var t0 = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        manifest.RegisterTelemetry(3m, 70m, t0, "sensor-1", new[] { CropVarietyType.Gulupa }, _clock, null);
        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(6), "sensor-1", new[] { CropVarietyType.Gulupa }, _clock, null);

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        manifest.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void RegisterTelemetry_MixedVarieties_AlertsWhenHassBreachesButGulupaIsWithinRange()
    {
        var manifest = CreateManifest(minTemp: 0m, maxTemp: 9m);
        manifest.ClearDomainEvents();
        var t0 = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        manifest.RegisterTelemetry(7.5m, 70m, t0, "sensor-1", new[] { CropVarietyType.Hass, CropVarietyType.Gulupa }, _clock, null);
        manifest.RegisterTelemetry(7.5m, 70m, t0.AddMinutes(6), "sensor-1", new[] { CropVarietyType.Hass, CropVarietyType.Gulupa }, _clock, null);

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Alert);
        manifest.DomainEvents.OfType<CargoManifestColdChainAlertedEvent>().Count().ShouldBe(1);
    }

    [Fact]
    public void RegisterTelemetry_ReadingBackInRange_BreaksConsecutiveStreak()
    {
        var manifest = CreateManifest(minTemp: 0m, maxTemp: 9m);
        manifest.ClearDomainEvents();
        var t0 = new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

        manifest.RegisterTelemetry(3m, 70m, t0, "sensor-1", new[] { CropVarietyType.Hass }, _clock, null);
        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(4), "sensor-1", new[] { CropVarietyType.Hass }, _clock, null);
        manifest.RegisterTelemetry(5m, 70m, t0.AddMinutes(5), "sensor-1", new[] { CropVarietyType.Hass }, _clock, null); // back in range
        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(6), "sensor-1", new[] { CropVarietyType.Hass }, _clock, null);
        manifest.RegisterTelemetry(3m, 70m, t0.AddMinutes(10), "sensor-1", new[] { CropVarietyType.Hass }, _clock, null);

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        manifest.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void UpdateObservations_WhenCancelled_Throws()
    {
        var manifest = CreateManifest();
        manifest.Cancel(_clock, null);

        var ex = Should.Throw<BusinessRuleException>(() => manifest.UpdateObservations("x"));
        ex.Code.ShouldBe("CARGO_MANIFEST_CANCELLED");
    }
}
