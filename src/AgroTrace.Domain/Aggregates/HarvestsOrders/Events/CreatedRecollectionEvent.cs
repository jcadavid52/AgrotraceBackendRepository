using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders.Events
{
    public class CreatedRecollectionEvent : DomainEvent
    {
        public CreatedRecollectionEvent()
        {
        }

        public CreatedRecollectionEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId) : base(aggregateId, clock, correlationId)
        {

        }
    }
}
