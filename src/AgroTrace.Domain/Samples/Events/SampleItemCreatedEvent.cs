using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Samples.Events
{
    public sealed class SampleItemCreatedEvent : DomainEvent
    {
        // Requerido por System.Text.Json para reconstruir el evento desde el outbox.
        public SampleItemCreatedEvent()
        {
        }

        public SampleItemCreatedEvent(Guid aggregateId, IClock clock, string? correlationId, string name)
            : base(aggregateId, clock, correlationId) => Name = name;

        public string Name { get; init; } = string.Empty;
    }
}
