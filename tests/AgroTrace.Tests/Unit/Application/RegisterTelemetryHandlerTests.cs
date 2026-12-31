using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.CargoManifests.Events;
using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class RegisterTelemetryHandlerTests
{
    private static readonly Guid ManifestId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid FarmId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private readonly ICargoManifestRepository _cargoManifestRepository = Substitute.For<ICargoManifestRepository>();
    private readonly ISensorRepository _sensorRepository = Substitute.For<ISensorRepository>();
    private readonly IHarvestOrderRepository _harvestOrderRepository = Substitute.For<IHarvestOrderRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private RegisterTelemetryHandler CreateHandler() =>
        new(_cargoManifestRepository, _sensorRepository, _harvestOrderRepository, _clock, _correlation);

    [Fact]
    public async Task Handle_ManifestNotFound_ThrowsNotFound()
    {
        _cargoManifestRepository.GetByIdAsync(ManifestId, Arg.Any<CancellationToken>()).Returns((CargoManifest?)null);

        var ex = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(NewCommand(), CancellationToken.None));

        ex.Code.ShouldBe("CARGO_MANIFEST_NOT_FOUND");
        await _sensorRepository.DidNotReceiveWithAnyArgs().ExistsByIdAsync(default!, default);
    }

    [Fact]
    public async Task Handle_SensorNotFound_ThrowsNotFound()
    {
        var manifest = CreateManifest();
        _cargoManifestRepository.GetByIdAsync(ManifestId, Arg.Any<CancellationToken>()).Returns(manifest);
        _sensorRepository.ExistsByIdAsync("sensor-1", Arg.Any<CancellationToken>()).Returns(false);

        var ex = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(NewCommand(), CancellationToken.None));

        ex.Code.ShouldBe("SENSOR_NOT_FOUND");
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs()
            .GetVarietyTypesByHarvestOrderIdsAsync(default!, default);
    }

    [Fact]
    public async Task Handle_ValidCommand_RegistersTelemetryOnManifest()
    {
        var manifest = CreateManifest();
        _cargoManifestRepository.GetByIdAsync(ManifestId, Arg.Any<CancellationToken>()).Returns(manifest);
        _sensorRepository.ExistsByIdAsync("sensor-1", Arg.Any<CancellationToken>()).Returns(true);
        _harvestOrderRepository.GetVarietyTypesByHarvestOrderIdsAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { CropVarietyType.Hass });
        _correlation.CorrelationId.Returns("corr-1");

        await CreateHandler().Handle(NewCommand(), CancellationToken.None);

        manifest.Telemetries.Count.ShouldBe(1);
        var telemetry = manifest.Telemetries.Single();
        telemetry.TemperatureCelsius.ShouldBe(5m);
        telemetry.RelativeHumidity.ShouldBe(70m);
        telemetry.SensorId.ShouldBe("sensor-1");
        telemetry.CargoManifestId.ShouldBe(manifest.Id);
        telemetry.TimeInfo.ShouldBe(new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero));
        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
    }

    [Fact]
    public async Task Handle_ReadingOutsideRange_MarksManifestAsAlertAndRaisesEvent()
    {
        var manifest = CreateManifest(minTemp: 2m, maxTemp: 8m);
        _cargoManifestRepository.GetByIdAsync(ManifestId, Arg.Any<CancellationToken>()).Returns(manifest);
        _sensorRepository.ExistsByIdAsync("sensor-1", Arg.Any<CancellationToken>()).Returns(true);
        _harvestOrderRepository.GetVarietyTypesByHarvestOrderIdsAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { CropVarietyType.Hass });
        _correlation.CorrelationId.Returns("corr-1");

        await CreateHandler().Handle(NewCommand(temperatureCelsius: 10m), CancellationToken.None);

        manifest.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Alert);
        var evt = manifest.DomainEvents.OfType<CargoManifestColdChainAlertedEvent>().Single();
        evt.AggregateId.ShouldBe(manifest.Id);
        evt.CorrelationId.ShouldBe("corr-1");
        evt.TemperatureCelsius.ShouldBe(10m);
        evt.SensorId.ShouldBe("sensor-1");
        evt.DetectedAt.ShouldBe(new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task Handle_PassesManifestHarvestOrderIdsToRepository()
    {
        var manifest = CreateManifest();
        _cargoManifestRepository.GetByIdAsync(ManifestId, Arg.Any<CancellationToken>()).Returns(manifest);
        _sensorRepository.ExistsByIdAsync("sensor-1", Arg.Any<CancellationToken>()).Returns(true);
        _harvestOrderRepository.GetVarietyTypesByHarvestOrderIdsAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { CropVarietyType.Gulupa });

        await CreateHandler().Handle(NewCommand(), CancellationToken.None);

        await _harvestOrderRepository.Received(1).GetVarietyTypesByHarvestOrderIdsAsync(
            Arg.Is<IReadOnlyCollection<Guid>>(ids => ids.SequenceEqual(manifest.HarvestOrderIds)),
            Arg.Any<CancellationToken>());
    }

    private static RegisterTelemetryCommand NewCommand(decimal temperatureCelsius = 5m) =>
        new(
            temperatureCelsius,
            70m,
            new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
            ManifestId,
            "sensor-1");

    private static CargoManifest CreateManifest(decimal minTemp = 2m, decimal maxTemp = 8m)
    {
        return CargoManifest.Create(
            new DateOnly(2026, 12, 25),
            new TimeOnly(8, 0, 0),
            1000m,
            20,
            minTemp,
            maxTemp,
            null,
            FarmId,
            10,
            20,
            30,
            new[] { Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
            new FixedBusinessTimeZone("America/Bogota"),
            new FixedClock(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)),
            null);
    }
}
