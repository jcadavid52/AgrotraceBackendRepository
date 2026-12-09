using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.Farms.Events
{
    public sealed class FarmCreatedEvent : DomainEvent
    {
        public FarmCreatedEvent()
        {
        }

        public FarmCreatedEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            string name,
            string code)
            : base(aggregateId, clock, correlationId)
        {
            Name = name;
            Code = code;
        }

        public string Name { get; init; } = string.Empty;

        public string Code { get; init; } = string.Empty;
    }
}
