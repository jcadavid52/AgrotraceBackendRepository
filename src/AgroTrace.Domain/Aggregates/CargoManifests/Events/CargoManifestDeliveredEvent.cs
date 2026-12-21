using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CargoManifests.Events
{
    public class CargoManifestDeliveredEvent : DomainEvent
    {
        public CargoManifestDeliveredEvent() { }

        public CargoManifestDeliveredEvent(Guid aggregateId, IClock clock, string? correlationId)
            : base(aggregateId, clock, correlationId)
        {
        }
    }
}
