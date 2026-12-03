namespace AgroTrace.Domain.Common;

public abstract class SoftDeletableEntity<TId> : AuditableEntity<TId>, ISoftDeletable
    where TId : notnull
{
    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    public string? DeletedBy { get; private set; }

    protected SoftDeletableEntity(TId id) : base(id) { }

    protected SoftDeletableEntity() { }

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
