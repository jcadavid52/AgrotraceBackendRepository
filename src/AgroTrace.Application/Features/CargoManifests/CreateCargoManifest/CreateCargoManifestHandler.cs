using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.CargoManifests.CreateCargoManifest
{
    public sealed class CreateCargoManifestHandler
                : IRequestHandler<CreateCargoManifestCommand, CreateCargoManifestResult>

    {
        private readonly ICargoManifestRepository _cargoManifestRepository;
        private readonly IHarvestOrderRepository _harvestOrderRepository;
        private readonly IFarmRepository _farmRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IPlotRepository _plotRepository;
        private readonly IDestinationPlantRepository _destinationPlantRepository;
        private readonly IClock _clock;
        private readonly IBusinessTimeZone _businessTimeZone;
        private readonly ICorrelationIdAccessor _correlationIdAccessor;


        public CreateCargoManifestHandler(
            ICargoManifestRepository cargoManifestRepository,
            IHarvestOrderRepository harvestOrderRepository,
            IFarmRepository farmRepository,
            IVehicleRepository vehicleRepository,
            IDriverRepository driverRepository,
            IPlotRepository plotRepository,
            IDestinationPlantRepository destinationPlantRepository,
            IClock clock,
            IBusinessTimeZone businessTimeZone,
            ICorrelationIdAccessor correlationIdAccessor)
        {
            _cargoManifestRepository = cargoManifestRepository;
            _harvestOrderRepository = harvestOrderRepository;
            _farmRepository = farmRepository;
            _vehicleRepository = vehicleRepository;
            _driverRepository = driverRepository;
            _plotRepository = plotRepository;
            _destinationPlantRepository = destinationPlantRepository;
            _clock = clock;
            _businessTimeZone = businessTimeZone;
            _correlationIdAccessor = correlationIdAccessor;
        }

        public async Task<CreateCargoManifestResult> Handle(CreateCargoManifestCommand request, CancellationToken cancellationToken)
        {
            await EnsureReferencesExistAsync(request, cancellationToken);

            var harvestOrders = await GetExistingHarvestOrdersAsync(request.HarvestOrderIds, cancellationToken);

            ValidateHarvestOrderWithCollections(harvestOrders);
            await ValidateHarvestOrderWithCargoManifest(request.HarvestOrderIds, cancellationToken);
            await ValidateSameFarm(harvestOrders, request.FarmId, cancellationToken);

            decimal totalShippedWeight = harvestOrders.Sum(order => order.CumulativeKilograms ?? 0m);
            int totalShippedCrates = harvestOrders
                .SelectMany(order => order.HarvestCollections)
                .Sum(collection => collection.QuantityCrates);

            if (totalShippedWeight <= 0 || totalShippedCrates <= 0)
            {
                throw new ConflictException(
                    "CARGO_MANIFEST_TOTALS_INVALID",
                    "Los totales calculados de la carga deben ser mayores a cero.");
            }

            var cargoManifest = CargoManifest.Create(
               request.DateScheduledDeparture,
               request.TimeScheduledDeparture,
               totalShippedWeight,
               totalShippedCrates,
               request.MinTemperatureCelsius,
               request.MaxTemperatureCelsius,
               request.Observations,
               request.FarmId,
               request.VehicleId,
               request.DriverId,
               request.DestinationPlantId,
               request.HarvestOrderIds,
               _businessTimeZone,
               _clock,
               _correlationIdAccessor.CorrelationId);

            await _cargoManifestRepository.AddAsync(cargoManifest, cancellationToken);

            return new CreateCargoManifestResult(
                cargoManifest.Id,
                cargoManifest.Code.Value,
                cargoManifest.ScheduledDeparture,
                cargoManifest.Status,
                cargoManifest.ColdChainStatus,
                cargoManifest.TotalShippedWeight,
                cargoManifest.TotalShippedCrates,
                cargoManifest.TemperatureRange.MinCelsius,
                cargoManifest.TemperatureRange.MaxCelsius,
                cargoManifest.FarmId,
                cargoManifest.VehicleId,
                cargoManifest.DriverId,
                cargoManifest.DestinationPlantId,
                cargoManifest.HarvestOrderIds.ToList());

        }

        private async Task ValidateHarvestOrderWithCargoManifest(IReadOnlyCollection<Guid> harvestOrderIds, CancellationToken cancellationToken)
        {
            var assignedOrderIds = await _cargoManifestRepository
                .GetAssignedHarvestOrderIdsAsync(harvestOrderIds, cancellationToken);

            if (assignedOrderIds.Count > 0)
            {
                throw new ConflictException(
                    "HARVEST_ORDER_ALREADY_ASSIGNED_TO_MANIFEST",
                    "Una o más órdenes de cosecha ya están asignadas a un manifiesto de carga.");
            }
        }

        private async Task<IReadOnlyCollection<HarvestOrder>> GetExistingHarvestOrdersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            var harvestOrders = await _harvestOrderRepository.GetByIdsAsync(ids, cancellationToken);

            var foundOrderIds = harvestOrders.Select(order => order.Id).ToHashSet();

            if (foundOrderIds.Count == 0)
            {
                throw new NotFoundException(
                    "HARVEST_ORDERS_NOT_FOUND",
                    "Una o más órdenes de cosecha no fueron encontradas.");
            }

            return harvestOrders;
        }

        private static void ValidateHarvestOrderWithCollections(IReadOnlyCollection<HarvestOrder> harvestOrders)
        {
            var ordersWithoutCollections = harvestOrders
                .Where(order => order.HarvestCollections.Count == 0 || order.CumulativeKilograms is null || order.CumulativeKilograms <= 0)
                .Select(order => order.Id);

            if (ordersWithoutCollections.Any())
            {
                throw new ConflictException(
                    "HARVEST_ORDER_WITHOUT_COLLECTIONS",
                    "Una o más órdenes de cosecha no tienen recolecciones registradas.");
            }
        }

        private async Task EnsureReferencesExistAsync(
            CreateCargoManifestCommand request,
            CancellationToken cancellationToken)
        {
            if (!await _farmRepository.ExistsByIdAsync(request.FarmId, cancellationToken))
            {
                throw new NotFoundException("FARM_NOT_FOUND", "No se encontró la finca especificada.");
            }

            if (!await _vehicleRepository.ExistsByIdAsync(request.VehicleId, cancellationToken))
            {
                throw new NotFoundException("VEHICLE_NOT_FOUND", "No se encontró el vehículo especificado.");
            }

            if (!await _driverRepository.ExistsByIdAsync(request.DriverId, cancellationToken))
            {
                throw new NotFoundException("DRIVER_NOT_FOUND", "No se encontró el conductor especificado.");
            }

            if (!await _destinationPlantRepository.ExistsByIdAsync(request.DestinationPlantId, cancellationToken))
            {
                throw new NotFoundException("DESTINATION_PLANT_NOT_FOUND", "No se encontró la planta de destino especificada.");
            }
        }

        private async Task ValidateSameFarm(IReadOnlyCollection<HarvestOrder> harvestOrders, Guid farmId, CancellationToken cancellationToken)
        {
            var plotIds = harvestOrders
                .Select(ho => ho.PlotId)
                .ToHashSet();

            var farmIds = await _plotRepository.GetIdsFarmByIdsAsync(plotIds, cancellationToken);

            if (farmIds.Any(id => id != farmId))
            {
                throw new ConflictException(
                    "HARVEST_ORDER_FARM_MISMATCH",
                    "Todas las órdenes de cosecha deben pertenecer a la misma finca del manifiesto.");
            }
        }
    }
}
