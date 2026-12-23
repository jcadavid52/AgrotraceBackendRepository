using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.CargoManifests.CreateCargoManifest;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.CargoManifests.Events;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateCargoManifestHandlerTests
{
    private static readonly Guid FarmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid OtherFarmId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid PlotId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private const int VehicleId = 10;
    private const int DriverId = 20;
    private const int DestinationPlantId = 30;

    private readonly ICargoManifestRepository _cargoManifestRepository = Substitute.For<ICargoManifestRepository>();
    private readonly IHarvestOrderRepository _harvestOrderRepository = Substitute.For<IHarvestOrderRepository>();
    private readonly IFarmRepository _farmRepository = Substitute.For<IFarmRepository>();
    private readonly IVehicleRepository _vehicleRepository = Substitute.For<IVehicleRepository>();
    private readonly IDriverRepository _driverRepository = Substitute.For<IDriverRepository>();
    private readonly IPlotRepository _plotRepository = Substitute.For<IPlotRepository>();
    private readonly IDestinationPlantRepository _destinationPlantRepository = Substitute.For<IDestinationPlantRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly FixedBusinessTimeZone _businessTimeZone = new("America/Bogota");

    private CreateCargoManifestHandler CreateHandler() =>
        new(_cargoManifestRepository, _harvestOrderRepository, _farmRepository, _vehicleRepository,
            _driverRepository, _plotRepository, _destinationPlantRepository, _clock, _businessTimeZone, _correlation);

    private HarvestOrder CreateHarvestOrderWithCollection(Guid plotId, decimal weightKg = 100m, int crates = 5)
    {
        var order = HarvestOrder.Create(
            new DateOnly(2026, 12, 20),
            new TimeOnly(8, 0, 0),
            1000m,
            null,
            plotId,
            Guid.NewGuid(),
            CutType.FIRST_EXPORT,
            _clock,
            _businessTimeZone,
            null);

        order.CreateCollection(
            _clock,
            Guid.NewGuid(),
            crates,
            weightKg,
            null,
            new DateOnly(2026, 12, 20),
            new TimeOnly(9, 0, 0),
            _businessTimeZone);
        return order;
    }

    private void SetupReferencesExist()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _vehicleRepository.ExistsByIdAsync(VehicleId, Arg.Any<CancellationToken>()).Returns(true);
        _driverRepository.ExistsByIdAsync(DriverId, Arg.Any<CancellationToken>()).Returns(true);
        _destinationPlantRepository.ExistsByIdAsync(DestinationPlantId, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsManifestAndReturnsResult()
    {
        SetupReferencesExist();
        var order = CreateHarvestOrderWithCollection(PlotId, weightKg: 250m, crates: 10);
        var order2 = CreateHarvestOrderWithCollection(PlotId, weightKg: 150m, crates: 6);

        _harvestOrderRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { order, order2 });
        _cargoManifestRepository.GetAssignedHarvestOrderIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<Guid>());
        _plotRepository.GetIdsFarmByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { FarmId });

        var command = new CreateCargoManifestCommandBuilder()
            .WithFarmId(FarmId)
            .WithVehicleId(VehicleId)
            .WithDriverId(DriverId)
            .WithDestinationPlantId(DestinationPlantId)
            .WithHarvestOrderIds(new[] { order.Id, order2.Id })
            .Build();

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.Code.ShouldStartWith("MAN-");
        result.ScheduledDeparture.ShouldBe(_businessTimeZone.ToDateTimeOffset(command.DateScheduledDeparture, command.TimeScheduledDeparture));
        result.Status.ShouldBe(CargoManifestStatus.InProgress);
        result.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        result.TotalShippedWeight.ShouldBe(400m);
        result.TotalShippedCrates.ShouldBe(16);
        result.MinTemperatureCelsius.ShouldBe(command.MinTemperatureCelsius);
        result.MaxTemperatureCelsius.ShouldBe(command.MaxTemperatureCelsius);
        result.FarmId.ShouldBe(FarmId);
        result.VehicleId.ShouldBe(VehicleId);
        result.DriverId.ShouldBe(DriverId);
        result.DestinationPlantId.ShouldBe(DestinationPlantId);
        result.HarvestOrderIds.Count.ShouldBe(2);

        await _cargoManifestRepository.Received(1).AddAsync(
            Arg.Is<CargoManifest>(m =>
                m.FarmId == FarmId
                && m.VehicleId == VehicleId
                && m.DriverId == DriverId
                && m.DestinationPlantId == DestinationPlantId
                && m.TotalShippedWeight == 400m
                && m.TotalShippedCrates == 16
                && m.Status == CargoManifestStatus.InProgress
                && m.ColdChainStatus == CargoManifestColdChainStatus.Stable
                && m.DomainEvents.OfType<CreatedCargoManifestEvent>().Count() == 1
                && m.DomainEvents.OfType<CreatedCargoManifestEvent>().Single().CorrelationId == "corr-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownFarm_ThrowsNotFoundAndDoesNotAdd()
    {
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(false);
        _vehicleRepository.ExistsByIdAsync(VehicleId, Arg.Any<CancellationToken>()).Returns(true);
        _driverRepository.ExistsByIdAsync(DriverId, Arg.Any<CancellationToken>()).Returns(true);
        _destinationPlantRepository.ExistsByIdAsync(DestinationPlantId, Arg.Any<CancellationToken>()).Returns(true);

        var command = new CreateCargoManifestCommandBuilder().WithFarmId(FarmId).Build();
        var ex = await Should.ThrowAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("FARM_NOT_FOUND");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownVehicle_ThrowsNotFound()
    {
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _vehicleRepository.ExistsByIdAsync(VehicleId, Arg.Any<CancellationToken>()).Returns(false);
        _driverRepository.ExistsByIdAsync(DriverId, Arg.Any<CancellationToken>()).Returns(true);
        _destinationPlantRepository.ExistsByIdAsync(DestinationPlantId, Arg.Any<CancellationToken>()).Returns(true);

        var command = new CreateCargoManifestCommandBuilder().WithFarmId(FarmId).WithVehicleId(VehicleId).Build();
        var ex = await Should.ThrowAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("VEHICLE_NOT_FOUND");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownDriver_ThrowsNotFound()
    {
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _vehicleRepository.ExistsByIdAsync(VehicleId, Arg.Any<CancellationToken>()).Returns(true);
        _driverRepository.ExistsByIdAsync(DriverId, Arg.Any<CancellationToken>()).Returns(false);
        _destinationPlantRepository.ExistsByIdAsync(DestinationPlantId, Arg.Any<CancellationToken>()).Returns(true);

        var command = new CreateCargoManifestCommandBuilder().WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).Build();
        var ex = await Should.ThrowAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("DRIVER_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_UnknownDestinationPlant_ThrowsNotFound()
    {
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _vehicleRepository.ExistsByIdAsync(VehicleId, Arg.Any<CancellationToken>()).Returns(true);
        _driverRepository.ExistsByIdAsync(DriverId, Arg.Any<CancellationToken>()).Returns(true);
        _destinationPlantRepository.ExistsByIdAsync(DestinationPlantId, Arg.Any<CancellationToken>()).Returns(false);

        var command = new CreateCargoManifestCommandBuilder()
            .WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).WithDestinationPlantId(DestinationPlantId).Build();
        var ex = await Should.ThrowAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("DESTINATION_PLANT_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_HarvestOrdersNotFound_ThrowsNotFound()
    {
        SetupReferencesExist();
        _harvestOrderRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<HarvestOrder>());

        var command = new CreateCargoManifestCommandBuilder().WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).WithDestinationPlantId(DestinationPlantId).Build();
        var ex = await Should.ThrowAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("HARVEST_ORDERS_NOT_FOUND");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_HarvestOrderWithoutCollections_ThrowsConflict()
    {
        SetupReferencesExist();
        var orderWithoutCollections = HarvestOrder.Create(
            new DateOnly(2026, 12, 20), new TimeOnly(8, 0, 0), 1000m, null,
            PlotId, Guid.NewGuid(), CutType.FIRST_EXPORT, _clock, _businessTimeZone, null);

        _harvestOrderRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { orderWithoutCollections });

        var command = new CreateCargoManifestCommandBuilder()
            .WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).WithDestinationPlantId(DestinationPlantId)
            .WithHarvestOrderIds(new[] { orderWithoutCollections.Id }).Build();

        var ex = await Should.ThrowAsync<ConflictException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("HARVEST_ORDER_WITHOUT_COLLECTIONS");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_HarvestOrderAlreadyAssignedToManifest_ThrowsConflict()
    {
        SetupReferencesExist();
        var order = CreateHarvestOrderWithCollection(PlotId);
        _harvestOrderRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { order });
        _cargoManifestRepository.GetAssignedHarvestOrderIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { order.Id });

        var command = new CreateCargoManifestCommandBuilder()
            .WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).WithDestinationPlantId(DestinationPlantId)
            .WithHarvestOrderIds(new[] { order.Id }).Build();

        var ex = await Should.ThrowAsync<ConflictException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("HARVEST_ORDER_ALREADY_ASSIGNED_TO_MANIFEST");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_HarvestOrderFromDifferentFarm_ThrowsConflict()
    {
        SetupReferencesExist();
        var order = CreateHarvestOrderWithCollection(PlotId);
        _harvestOrderRepository.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { order });
        _cargoManifestRepository.GetAssignedHarvestOrderIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<Guid>());
        _plotRepository.GetIdsFarmByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new[] { OtherFarmId });

        var command = new CreateCargoManifestCommandBuilder()
            .WithFarmId(FarmId).WithVehicleId(VehicleId).WithDriverId(DriverId).WithDestinationPlantId(DestinationPlantId)
            .WithHarvestOrderIds(new[] { order.Id }).Build();

        var ex = await Should.ThrowAsync<ConflictException>(() => CreateHandler().Handle(command, CancellationToken.None));

        ex.Code.ShouldBe("HARVEST_ORDER_FARM_MISMATCH");
        await _cargoManifestRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }
}

