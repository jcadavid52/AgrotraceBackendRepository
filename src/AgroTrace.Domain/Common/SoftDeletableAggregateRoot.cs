namespace AgroTrace.Domain.Common;

public abstract class SoftDeletableAggregateRoot<TId> : AuditableAggregateRoot<TId>, ISoftDeletable
    where TId : notnull
{
    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    public string? DeletedBy { get; private set; }

    protected SoftDeletableAggregateRoot(TId id) : base(id) { }

    protected SoftDeletableAggregateRoot() { }

    public void SoftDelete(DateTimeOffset at, string? by)
    {
        IsDeleted = true;
        DeletedAt = at;
        DeletedBy = by;
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        DeletedBy = null;
    }
}
