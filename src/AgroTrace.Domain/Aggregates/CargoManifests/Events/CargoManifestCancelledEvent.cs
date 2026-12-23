using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CargoManifests.Events
{
    public class CargoManifestCancelledEvent : DomainEvent
    {
        public CargoManifestCancelledEvent() { }

        public CargoManifestCancelledEvent(Guid aggregateId, IClock clock, string? correlationId)
            : base(aggregateId, clock, correlationId)
        {
        }
    }
}
