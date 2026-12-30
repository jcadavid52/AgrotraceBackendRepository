using AgroTrace.Domain.Aggregates.CargoManifests.Entities;
using AgroTrace.Domain.Aggregates.CargoManifests.Events;
using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.CargoManifests
{
    public sealed class CargoManifest : AuditableAggregateRoot<Guid>
    {
        private readonly List<Guid> _harvestOrderIds = new();
        private readonly List<Telemetry> _telemetries = new();

        private CargoManifest() { }

        private CargoManifest(
            DateTimeOffset scheduledDeparture,
            decimal totalShippedWeight,
            CodeManifest code,
            CargoManifestStatus status,
            int totalShippedCrates,
            CargoManifestColdChainStatus coldChainStatus,
            TemperatureRange temperatureRange,
            string? observations,
            Guid farmId,
            int vehicleId,
            int driverId,
            int destinationPlantId,
            IReadOnlyCollection<Guid> harvestOrderIds) : base(Guid.NewGuid())
        {
            if (scheduledDeparture == default)
            {
                throw new BusinessRuleException("DATETIME_SCHEDULEDDEPARTURE_REQUIRED", "La fecha y hora de salida programada es obligatoria");
            }

            if (totalShippedWeight <= 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_TOTAL_SHIPPED_WEIGHT_INVALID", "El peso total de las órdenes de cosecha es inválido");
            }

            if (code is null)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_CODE", "El código del manifiesto de carga es obligatorio");
            }

            if (totalShippedCrates <= 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_TOTAL_SHIPPED_CRATES_INVALID", "El total de las jabas de las órdenes de cosecha es inválido");
            }

            if (temperatureRange is null)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_TEMPERATURE_RANGE_REQUIRED", "El rango de temperatura es obligatorio");
            }

            if (farmId == Guid.Empty)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_FARM_REQUIRED", "La finca es obligatoria.");
            }

            if (vehicleId <= 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_VEHICLE_REQUIRED", "El vehículo es obligatorio.");
            }

            if (driverId <= 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_DRIVER_REQUIRED", "El conductor es obligatorio.");
            }

            if (destinationPlantId <= 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_DESTINATION_PLANT_REQUIRED", "La planta de destino es obligatoria.");
            }

            if (harvestOrderIds is null || harvestOrderIds.Count == 0)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_HARVEST_ORDERS_REQUIRED", "El manifiesto de carga debe tener al menos una orden de cosecha.");
            }

            if (harvestOrderIds.Any(id => id == Guid.Empty))
            {
                throw new BusinessRuleException("CARGO_MANIFEST_HARVEST_ORDER_ID_INVALID", "El identificador de la orden de cosecha es inválido.");
            }

            if (harvestOrderIds.Count != harvestOrderIds.Distinct().Count())
            {
                throw new BusinessRuleException("CARGO_MANIFEST_HARVEST_ORDERS_DUPLICATED", "El manifiesto de carga no puede contener órdenes de cosecha duplicadas.");
            }

            ScheduledDeparture = scheduledDeparture;
            TotalShippedWeight = totalShippedWeight;
            Code = code;
            Status = status;
            TotalShippedCrates = totalShippedCrates;
            ColdChainStatus = coldChainStatus;
            TemperatureRange = temperatureRange;
            Observations = string.IsNullOrWhiteSpace(observations) ? null : observations.Trim();
            FarmId = farmId;
            VehicleId = vehicleId;
            DriverId = driverId;
            DestinationPlantId = destinationPlantId;
            _harvestOrderIds = harvestOrderIds.ToList();
        }

        public static CargoManifest Create(
            DateOnly dateScheduledDeparture,
            TimeOnly timeScheduledDeparture,
            decimal totalShippedWeight,
            int totalShippedCrates,
            decimal minTemperatureCelsius,
            decimal maxTemperatureCelsius,
            string? observations,
            Guid farmId,
            int vehicleId,
            int driverId,
            int destinationPlantId,
            IReadOnlyCollection<Guid> harvestOrderIds,
            IBusinessTimeZone businessTimeZone,
            IClock clock,
            string? correlationId)
        {
            if (dateScheduledDeparture == default)
            {
                throw new BusinessRuleException("DATE_SCHEDULEDDEPARTURE_REQUIRED", "La fecha de salida programada es obligatoria");
            }

            if (timeScheduledDeparture == default)
            {
                throw new BusinessRuleException("TIME_SCHEDULEDDEPARTURE_REQUIRED", "La hora de salida programada es obligatoria");
            }

            var code = CodeManifest.Create(
                businessTimeZone,
                dateScheduledDeparture,
                timeScheduledDeparture);

            var dateTimeScheduledDeparture = businessTimeZone.ToDateTimeOffset(dateScheduledDeparture, timeScheduledDeparture);
            var temperatureRange = TemperatureRange.Create(minTemperatureCelsius, maxTemperatureCelsius);
            var cargoManifest = new CargoManifest(
                dateTimeScheduledDeparture,
                totalShippedWeight,
                code,
                CargoManifestStatus.InProgress,
                totalShippedCrates,
                CargoManifestColdChainStatus.Stable,
                temperatureRange,
                observations,
                farmId,
                vehicleId,
                driverId,
                destinationPlantId,
                harvestOrderIds);

            cargoManifest.Raise(new CreatedCargoManifestEvent(
                cargoManifest.Id,
                clock,
                correlationId,
                cargoManifest.Code.Value,
                cargoManifest.ScheduledDeparture,
                cargoManifest.FarmId,
                cargoManifest.VehicleId,
                cargoManifest.DriverId,
                cargoManifest.DestinationPlantId,
                cargoManifest.HarvestOrderIds.ToList(),
                cargoManifest.TotalShippedWeight,
                cargoManifest.TotalShippedCrates,
                cargoManifest.Status,
                cargoManifest.ColdChainStatus,
                cargoManifest.TemperatureRange.MinCelsius,
                cargoManifest.TemperatureRange.MaxCelsius));

            return cargoManifest;
        }

        public void MarkAsDelivered(IClock clock, string? correlationId)
        {
            EnsureNotCancelled();

            if (Status == CargoManifestStatus.Delivered)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_ALREADY_DELIVERED", "El manifiesto de carga ya fue entregado.");
            }

            Status = CargoManifestStatus.Delivered;
            Raise(new CargoManifestDeliveredEvent(Id, clock, correlationId));
        }

        public void Cancel(IClock clock, string? correlationId)
        {
            if (Status == CargoManifestStatus.Delivered)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_DELIVERED_CANNOT_CANCEL", "No se puede cancelar un manifiesto de carga entregado.");
            }

            if (Status == CargoManifestStatus.Cancelled)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_ALREADY_CANCELLED", "El manifiesto de carga ya fue cancelado.");
            }

            Status = CargoManifestStatus.Cancelled;
            Raise(new CargoManifestCancelledEvent(Id, clock, correlationId));
        }

        public void MarkColdChainAsStable()
        {
            EnsureNotCancelled();
            ColdChainStatus = CargoManifestColdChainStatus.Stable;
        }

        public void MarkColdChainAsAlert(
            decimal temperatureCelsius,
            DateTimeOffset detectedAt,
            string sensorId,
            IClock clock,
            string? correlationId)
        {
            EnsureNotCancelled();

            if (ColdChainStatus == CargoManifestColdChainStatus.Alert)
            {
                return;
            }

            ColdChainStatus = CargoManifestColdChainStatus.Alert;
            Raise(new CargoManifestColdChainAlertedEvent(
                Id,
                clock,
                correlationId,
                temperatureCelsius,
                detectedAt,
                sensorId));
        }

        public Telemetry RegisterTelemetry(
            decimal temperatureCelsius,
            decimal relativeHumidity,
            DateTimeOffset timeInfo,
            string sensorId,
            IReadOnlyCollection<CropVarietyType> varietyTypes,
            IClock clock,
            string? correlationId)
        {
            EnsureNotCancelled();

            if (Status == CargoManifestStatus.Delivered)
            {
                throw new BusinessRuleException(
                    "CARGO_MANIFEST_DELIVERED_CANNOT_REGISTER_TELEMETRY",
                    "No se puede registrar telemetría en un manifiesto de carga entregado.");
            }

            if (varietyTypes is null || varietyTypes.Count == 0)
            {
                throw new BusinessRuleException(
                    "CARGO_MANIFEST_VARIETIES_REQUIRED",
                    "No se encontraron variedades asociadas a las órdenes de cosecha del manifiesto.");
            }

            var telemetry = Telemetry.Create(
                temperatureCelsius,
                relativeHumidity,
                timeInfo,
                Id,
                sensorId);

            _telemetries.Add(telemetry);

            bool immediateBreach = TemperatureRange.IsOutside(temperatureCelsius);
            bool sustainedBreach = ColdChainOptimalRangePolicy.HasSustainedOutOfRangeBreach(
                _telemetries,
                varietyTypes,
                timeInfo);

            if ((immediateBreach || sustainedBreach) && ColdChainStatus != CargoManifestColdChainStatus.Alert)
            {
                MarkColdChainAsAlert(temperatureCelsius, timeInfo, sensorId, clock, correlationId);
            }

            return telemetry;
        }

        public void UpdateObservations(string? observations)
        {
            EnsureNotCancelled();
            Observations = string.IsNullOrWhiteSpace(observations) ? null : observations.Trim();
        }

        private void EnsureNotCancelled()
        {
            if (Status == CargoManifestStatus.Cancelled)
            {
                throw new BusinessRuleException("CARGO_MANIFEST_CANCELLED", "El manifiesto de carga está cancelado.");
            }
        }

        public DateTimeOffset ScheduledDeparture { get; private set; }
        public decimal TotalShippedWeight { get; private set; }
        public int TotalShippedCrates { get; private set; }
        public CodeManifest Code { get; private set; } = default!;
        public CargoManifestStatus Status { get; private set; }
        public CargoManifestColdChainStatus ColdChainStatus { get; private set; }
        public TemperatureRange TemperatureRange { get; private set; } = default!;
        public string? Observations { get; private set; }
        public Guid FarmId { get; private set; }

        public int VehicleId { get; private set; }
        public int DriverId { get; private set; }
        public int DestinationPlantId { get; private set; }

        public IReadOnlyCollection<Guid> HarvestOrderIds => _harvestOrderIds.AsReadOnly();

        public IReadOnlyCollection<Telemetry> Telemetries => _telemetries.AsReadOnly();
    }
}
