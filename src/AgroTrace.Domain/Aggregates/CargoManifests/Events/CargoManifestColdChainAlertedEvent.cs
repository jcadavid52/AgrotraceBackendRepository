using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CargoManifests.Events
{
    public class CargoManifestColdChainAlertedEvent : DomainEvent
    {
        public CargoManifestColdChainAlertedEvent() { }

        public CargoManifestColdChainAlertedEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            decimal temperatureCelsius,
            DateTimeOffset detectedAt,
            string sensorId)
            : base(aggregateId, clock, correlationId)
        {
            TemperatureCelsius = temperatureCelsius;
            DetectedAt = detectedAt;
            SensorId = sensorId;
        }

        public decimal TemperatureCelsius { get; private set; }
        public DateTimeOffset DetectedAt { get; private set; }
        public string SensorId { get; private set; } = string.Empty;
    }
}
