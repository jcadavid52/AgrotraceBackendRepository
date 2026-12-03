namespace AgroTrace.Domain.Common;

public interface ISoftDeletable
{
    bool IsDeleted { get; }

    DateTimeOffset? DeletedAt { get; }

    string? DeletedBy { get; }

    void SoftDelete(DateTimeOffset at, string? by);

    void Restore();
}
