namespace AgroTrace.Domain.Common;

public abstract class AuditableAggregateRoot<TId> : AggregateRoot<TId>, IAuditable, IHasVersion
    where TId : notnull
{
    public DateTimeOffset CreatedAt { get; private set; }

    public string CreatedBy { get; private set; } = string.Empty;

    public DateTimeOffset? UpdatedAt { get; private set; }

    public string UpdatedBy { get; private set; } = string.Empty;

    public long Version { get; private set; }

    protected AuditableAggregateRoot(TId id) : base(id) { }

    protected AuditableAggregateRoot() { }

    public void SetCreated(DateTimeOffset at, string? by)
    {
        CreatedAt = at;
        CreatedBy = by ?? "Admin";
    }

    public void SetUpdated(DateTimeOffset at, string? by)
    {
        UpdatedAt = at;
        UpdatedBy = by ?? "Admin";
    }

    /// <summary>Incrementado por el interceptor de persistencia como token de concurrencia.</summary>
    public void BumpVersion() => Version++;
}
