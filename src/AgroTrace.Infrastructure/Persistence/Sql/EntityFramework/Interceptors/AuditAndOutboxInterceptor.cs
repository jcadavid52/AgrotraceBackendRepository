using System.Security.Principal;
using System.Text.Json;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Interceptors;

/// <summary>
/// Audita entidades, persiste los eventos de dominio en el outbox y limpia los eventos de los aggregates.
/// </summary>
public sealed class AuditAndOutboxInterceptor : SaveChangesInterceptor
{
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public AuditAndOutboxInterceptor(
        IClock clock,
        ICurrentUser currentUser,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _clock = clock;
        _currentUser = currentUser;
        _correlationIdAccessor = correlationIdAccessor;
    }


    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not AgroTraceDbContext context)
        {
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        var now = _clock.UtcNow;
        var user = _currentUser.UserId;
        var entries = context.ChangeTracker.Entries().ToArray();

        foreach (var entry in entries)
        {
            if (entry.Entity is IAuditable auditable)
            {
                if (entry.State == EntityState.Added)
                {
                    auditable.SetCreated(now, user);
                }

                if (entry.State is EntityState.Added or EntityState.Modified)
                {
                    auditable.SetUpdated(now, user);
                }
            }

            if (entry.State == EntityState.Modified && entry.Entity is IHasVersion versioned)
            {
                versioned.BumpVersion();
            }
        }

        var events = entries
            .Where(entry => entry.Entity is IHasDomainEvents && entry.State is EntityState.Added or EntityState.Modified)
            .SelectMany(entry => ((IHasDomainEvents)entry.Entity).DomainEvents)
            .ToArray();

        foreach (var domainEvent in events)
        {
            context.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.GetType().AssemblyQualifiedName ?? domainEvent.GetType().FullName ?? string.Empty,
                Payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                OccurredAt = domainEvent.OccurredAt,
                CorrelationId = domainEvent.CorrelationId ?? _correlationIdAccessor.CorrelationId
            });
        }

        foreach (var entry in entries.Where(entry => entry.Entity is IHasDomainEvents))
        {
            ((IHasDomainEvents)entry.Entity).ClearDomainEvents();
        }

        context.ChangeTracker.DetectChanges();

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
