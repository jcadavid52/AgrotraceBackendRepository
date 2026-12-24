using AgroTrace.Application.Ports.In;

namespace AgroTrace.Application.Features.Telemetries.RegisterTelemetry;

public sealed record RegisterTelemetryCommand(
    decimal TemperatureCelsius,
    decimal RelativeHumidity,
    DateTimeOffset TimeInfo,
    Guid CargoManifestId,
    string SensorId) : ICommand;
