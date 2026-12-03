namespace AgroTrace.Domain.Common;

public interface IAuditable
{
    DateTimeOffset CreatedAt { get; }

    string CreatedBy { get; }

    DateTimeOffset? UpdatedAt { get; }

    string UpdatedBy { get; }

    void SetCreated(DateTimeOffset at, string? by);

    void SetUpdated(DateTimeOffset at, string? by);
}
