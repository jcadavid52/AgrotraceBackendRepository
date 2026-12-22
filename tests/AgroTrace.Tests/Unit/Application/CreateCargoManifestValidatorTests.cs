using AgroTrace.Application.Features.CargoManifests.CreateCargoManifest;
using AgroTrace.Domain.Aggregates.CargoManifests;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateCargoManifestValidatorTests
{
    private readonly CreateCargoManifestValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(new Builders.CreateCargoManifestCommandBuilder().Build());
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task DefaultDateScheduledDeparture_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithDateScheduledDeparture(default).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.DateScheduledDeparture));
    }

    [Fact]
    public async Task DefaultTimeScheduledDeparture_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithTimeScheduledDeparture(default).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.TimeScheduledDeparture));
    }

    [Fact]
    public async Task EmptyFarmId_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithFarmId(Guid.Empty).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.FarmId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveVehicleId_IsInvalid(int vehicleId)
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithVehicleId(vehicleId).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.VehicleId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveDriverId_IsInvalid(int driverId)
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithDriverId(driverId).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.DriverId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveDestinationPlantId_IsInvalid(int destinationPlantId)
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithDestinationPlantId(destinationPlantId).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.DestinationPlantId));
    }

    [Fact]
    public async Task EmptyHarvestOrderIds_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithHarvestOrderIds(Array.Empty<Guid>()).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.HarvestOrderIds));
    }

    [Fact]
    public async Task HarvestOrderIdsContainingEmptyGuid_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder()
            .WithHarvestOrderIds(new[] { Guid.NewGuid(), Guid.Empty })
            .Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.HarvestOrderIds));
    }

    [Fact]
    public async Task DuplicateHarvestOrderIds_IsInvalid()
    {
        var id = Guid.NewGuid();
        var command = new Builders.CreateCargoManifestCommandBuilder()
            .WithHarvestOrderIds(new[] { id, id })
            .Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.ErrorCode == "HARVEST_ORDER_IDS_DUPLICATED");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankObservations_IsInvalid(string observations)
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithObservations(observations).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.Observations));
    }

    [Fact]
    public async Task ObservationsLongerThan200Characters_IsInvalid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithObservations(new string('a', 201)).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CreateCargoManifestCommand.Observations));
    }

    [Fact]
    public async Task NullObservations_IsValid()
    {
        var command = new Builders.CreateCargoManifestCommandBuilder().WithObservations(null).Build();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.ShouldBeTrue();
    }
}
