using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;

public sealed class RegisterTelemetryHandler : IRequestHandler<RegisterTelemetryCommand>
{
    private readonly ICargoManifestRepository _cargoManifestRepository;
    private readonly ISensorRepository _sensorRepository;
    private readonly IHarvestOrderRepository _harvestOrderRepository;
    private readonly IClock _clock;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public RegisterTelemetryHandler(
        ICargoManifestRepository cargoManifestRepository,
        ISensorRepository sensorRepository,
        IHarvestOrderRepository harvestOrderRepository,
        IClock clock,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _cargoManifestRepository = cargoManifestRepository;
        _sensorRepository = sensorRepository;
        _harvestOrderRepository = harvestOrderRepository;
        _clock = clock;
        _correlationIdAccessor = correlationIdAccessor;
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

        var varietyTypes = await _harvestOrderRepository.GetVarietyTypesByHarvestOrderIdsAsync(cargoManifest.HarvestOrderIds, cancellationToken);

        cargoManifest.RegisterTelemetry(
            request.TemperatureCelsius,
            request.RelativeHumidity,
            request.TimeInfo,
            request.SensorId,
            varietyTypes,
            _clock,
            _correlationIdAccessor.CorrelationId);
    }
}
