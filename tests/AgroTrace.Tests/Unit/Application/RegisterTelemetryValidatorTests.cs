using AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class RegisterTelemetryValidatorTests
{
    private readonly RegisterTelemetryValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(NewCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task TemperatureBelowAbsoluteZero_IsInvalid()
    {
        var result = await _validator.ValidateAsync(NewCommand() with { TemperatureCelsius = -300m });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(RegisterTelemetryCommand.TemperatureCelsius));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task RelativeHumidityOutsideRange_IsInvalid(decimal humidity)
    {
        var result = await _validator.ValidateAsync(NewCommand() with { RelativeHumidity = humidity });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(RegisterTelemetryCommand.RelativeHumidity));
    }

    [Fact]
    public async Task DefaultTimeInfo_IsInvalid()
    {
        var result = await _validator.ValidateAsync(NewCommand() with { TimeInfo = default });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(RegisterTelemetryCommand.TimeInfo));
    }

    [Fact]
    public async Task EmptyCargoManifestId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(NewCommand() with { CargoManifestId = Guid.Empty });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(RegisterTelemetryCommand.CargoManifestId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptySensorId_IsInvalid(string sensorId)
    {
        var result = await _validator.ValidateAsync(NewCommand() with { SensorId = sensorId });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(RegisterTelemetryCommand.SensorId));
    }

    private static RegisterTelemetryCommand NewCommand() =>
        new(
            5m,
            70m,
            new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            "sensor-1");
}
