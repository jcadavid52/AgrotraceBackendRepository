using AgroTrace.Application.Exceptions;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;

public sealed class RegisterTelemetryHandler : IRequestHandler<RegisterTelemetryCommand>
{
    private readonly ICargoManifestRepository _cargoManifestRepository;
    private readonly ISensorRepository _sensorRepository;
    private readonly IHarvestOrderRepository _harvestOrderRepository;

    public RegisterTelemetryHandler(
        ICargoManifestRepository cargoManifestRepository,
        ISensorRepository sensorRepository,
        IHarvestOrderRepository harvestOrderRepository)
    {
        _cargoManifestRepository = cargoManifestRepository;
        _sensorRepository = sensorRepository;
        _harvestOrderRepository = harvestOrderRepository;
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

        var variertiesNames = await _harvestOrderRepository.GetVariertiesNamesWithIdsAsync(cargoManifest.HarvestOrderIds, cancellationToken);

        cargoManifest.RegisterTelemetry(
            request.TemperatureCelsius,
            request.RelativeHumidity,
            request.TimeInfo,
            request.SensorId,
            variertiesNames);
    }
}
