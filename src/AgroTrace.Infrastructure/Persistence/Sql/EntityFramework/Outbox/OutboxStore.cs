using AgroTrace.Application.Outbox;
using AgroTrace.Application.Ports.Out;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;

/// <summary>Adaptador de salida que implementa <see cref="IOutboxStore"/> sobre EF Core.</summary>
public sealed class OutboxStore : IOutboxStore
{
    private readonly AgroTraceDbContext _context;

    public OutboxStore(AgroTraceDbContext context) => _context = context;

    public async Task<IReadOnlyList<OutboxRecord>> GetPendingAsync(
        int maxRetries,
        int batchSize,
        CancellationToken cancellationToken = default) =>
        await _context.OutboxMessages
            .AsNoTracking()
            .Where(message => message.ProcessedAt == null && message.RetryCount < maxRetries)
            .OrderBy(message => message.OccurredAt)
            .Take(batchSize)
            .Select(message => new OutboxRecord(message.Id, message.EventType, message.Payload, message.RetryCount))
            .ToListAsync(cancellationToken);

    public async Task MarkProcessedAsync(Guid id, DateTimeOffset processedAt, CancellationToken cancellationToken = default)
    {
        var message = await _context.OutboxMessages.FindAsync([id], cancellationToken);

        if (message is null)
        {
            return;
        }

        message.ProcessedAt = processedAt;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkFailedAsync(Guid id, string error, CancellationToken cancellationToken = default)
    {
        var message = await _context.OutboxMessages.FindAsync([id], cancellationToken);

        if (message is null)
        {
            return;
        }

        message.RetryCount++;
        message.Error = error;
        await _context.SaveChangesAsync(cancellationToken);
    }
}
