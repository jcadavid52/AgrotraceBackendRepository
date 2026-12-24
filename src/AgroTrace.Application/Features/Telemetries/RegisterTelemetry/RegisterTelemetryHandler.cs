using AgroTrace.Application.Exceptions;
using AgroTrace.Domain.Aggregates.Telemetries;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.Telemetries.RegisterTelemetry;

public sealed class RegisterTelemetryHandler : IRequestHandler<RegisterTelemetryCommand>
{
    private readonly IRepository<Telemetry, Guid> _telemetryRepository;
    private readonly ICargoManifestRepository _cargoManifestRepository;
    private readonly ISensorRepository _sensorRepository;

    public RegisterTelemetryHandler(
        IRepository<Telemetry, Guid> telemetryRepository,
        ICargoManifestRepository cargoManifestRepository,
        ISensorRepository sensorRepository)
    {
        _telemetryRepository = telemetryRepository;
        _cargoManifestRepository = cargoManifestRepository;
        _sensorRepository = sensorRepository;
    }

    public async Task Handle(RegisterTelemetryCommand request, CancellationToken cancellationToken)
    {
        var cargoManifest = await _cargoManifestRepository.GetByIdAsync(request.CargoManifestId, cancellationToken);
        if (cargoManifest is null)
        {
            throw new NotFoundException(
                "CARGO_MANIFEST_NOT_FOUND",
                "No se encontró el manifiesto de carga especificado.");
        }

        var sensorExists = await _sensorRepository.ExistsByIdAsync(request.SensorId, cancellationToken);
        if (!sensorExists)
        {
            throw new NotFoundException(
                "SENSOR_NOT_FOUND",
                "No se encontró el sensor especificado.");
        }

        var telemetry = new Telemetry(
            request.TemperatureCelsius,
            request.RelativeHumidity,
            request.TimeInfo,
            request.CargoManifestId,
            request.SensorId);

        await _telemetryRepository.AddAsync(telemetry, cancellationToken);
    }
}
