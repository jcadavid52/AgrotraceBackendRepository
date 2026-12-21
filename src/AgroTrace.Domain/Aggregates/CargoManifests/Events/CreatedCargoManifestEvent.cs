using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CargoManifests.Events
{
    public class CreatedCargoManifestEvent : DomainEvent
    {
        public CreatedCargoManifestEvent() { }

        public CreatedCargoManifestEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            string code,
            DateTimeOffset scheduledDeparture,
            Guid farmId,
            int vehicleId,
            int driverId,
            int destinationPlantId,
            IReadOnlyCollection<Guid> harvestOrderIds,
            decimal totalShippedWeight,
            int totalShippedCrates,
            CargoManifestStatus status,
            CargoManifestColdChainStatus coldChainStatus,
            decimal minTemperatureCelsius,
            decimal maxTemperatureCelsius)
            : base(aggregateId, clock, correlationId)
        {
            Code = code;
            ScheduledDeparture = scheduledDeparture;
            FarmId = farmId;
            VehicleId = vehicleId;
            DriverId = driverId;
            DestinationPlantId = destinationPlantId;
            HarvestOrderIds = harvestOrderIds;
            TotalShippedWeight = totalShippedWeight;
            TotalShippedCrates = totalShippedCrates;
            Status = status;
            ColdChainStatus = coldChainStatus;
            MinTemperatureCelsius = minTemperatureCelsius;
            MaxTemperatureCelsius = maxTemperatureCelsius;
        }

        public string Code { get; init; } = string.Empty;
        public DateTimeOffset ScheduledDeparture { get; init; }
        public Guid FarmId { get; init; }
        public int VehicleId { get; init; }
        public int DriverId { get; init; }
        public int DestinationPlantId { get; init; }
        public IReadOnlyCollection<Guid> HarvestOrderIds { get; init; } = Array.Empty<Guid>();
        public decimal TotalShippedWeight { get; init; }
        public int TotalShippedCrates { get; init; }
        public CargoManifestStatus Status { get; init; }
        public CargoManifestColdChainStatus ColdChainStatus { get; init; }
        public decimal MinTemperatureCelsius { get; init; }
        public decimal MaxTemperatureCelsius { get; init; }
    }
}
