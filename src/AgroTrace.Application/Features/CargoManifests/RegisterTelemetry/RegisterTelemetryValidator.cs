using FluentValidation;

namespace AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;

public sealed class RegisterTelemetryValidator : AbstractValidator<RegisterTelemetryCommand>
{
    public RegisterTelemetryValidator()
    {
        RuleFor(command => command.TemperatureCelsius).GreaterThanOrEqualTo(-273.15m);
        RuleFor(command => command.RelativeHumidity).InclusiveBetween(0m, 100m);
        RuleFor(command => command.TimeInfo).NotEqual(default(DateTimeOffset));
        RuleFor(command => command.CargoManifestId).NotEmpty();
        RuleFor(command => command.SensorId).NotEmpty();
    }
}
