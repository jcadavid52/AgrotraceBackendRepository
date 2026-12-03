using AgroTrace.Application.Outbox;

namespace AgroTrace.Application.Ports.Out;

/// <summary>Puerto de salida: persistencia de mensajes pendientes de publicar.</summary>
public interface IOutboxStore
{
    Task<IReadOnlyList<OutboxRecord>> GetPendingAsync(int maxRetries, int batchSize, CancellationToken cancellationToken = default);

    Task MarkProcessedAsync(Guid id, DateTimeOffset processedAt, CancellationToken cancellationToken = default);

    Task MarkFailedAsync(Guid id, string error, CancellationToken cancellationToken = default);
}
