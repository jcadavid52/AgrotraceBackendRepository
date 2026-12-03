namespace AgroTrace.Domain.Common;

public interface IDomainEvent
{
    Guid EventId { get; }

    Guid AggregateId { get; }

    DateTimeOffset OccurredAt { get; }

    string? CorrelationId { get; }
}

/// <summary>
/// Evento de dominio. Las propiedades son init-only para poder reconstruirlo desde el outbox
/// sin introducir dependencias de serialización en el dominio.
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
    }

    protected DomainEvent(Guid aggregateId, IClock clock, string? correlationId = null)
    {
        EventId = Guid.NewGuid();
        AggregateId = aggregateId;
        OccurredAt = clock.UtcNow;
        CorrelationId = correlationId;
    }

    public Guid EventId { get; init; }

    public Guid AggregateId { get; init; }

    public DateTimeOffset OccurredAt { get; init; }

    public string? CorrelationId { get; init; }
}
