using System.Text.Json;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;

/// <summary>
/// Escribe el evento en el outbox dentro de la transacción del caso de uso.
/// No publica de forma inmediata: lo hace <see cref="OutboxDispatcherService"/>.
/// </summary>
public sealed class OutboxEventPublisher : IEventPublisher
{
    private readonly AgroTraceDbContext _context;
    private readonly IClock _clock;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public OutboxEventPublisher(
        AgroTraceDbContext context,
        IClock clock,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _context = context;
        _clock = clock;
        _correlationIdAccessor = correlationIdAccessor;
    }

    public Task PublishAsync(object @event, CancellationToken cancellationToken = default)
    {
        _context.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = @event.GetType().AssemblyQualifiedName ?? @event.GetType().FullName ?? string.Empty,
            Payload = JsonSerializer.Serialize(@event, @event.GetType()),
            OccurredAt = _clock.UtcNow,
            CorrelationId = _correlationIdAccessor.CorrelationId
        });

        return Task.CompletedTask;
    }
}
