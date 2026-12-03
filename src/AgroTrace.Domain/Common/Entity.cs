using System.Runtime.CompilerServices;

namespace AgroTrace.Domain.Common;

public abstract class Entity<TId> : IEntity<TId>, IEquatable<Entity<TId>>
    where TId : notnull
{
    private static readonly EqualityComparer<TId> IdComparer = EqualityComparer<TId>.Default;

    public TId Id { get; protected init; } = default!;

    protected Entity(TId id) => Id = id;

    protected Entity() { }

    // Dos entidades sin identificador (transitorias) NO son iguales aunque compartan el default(TId).
    private bool HasId => Id is not null && !IdComparer.Equals(Id, default!);

    public bool Equals(Entity<TId>? other)
    {
        if (other is null || GetType() != other.GetType())
        {
            return false;
        }

        if (!HasId || !other.HasId)
        {
            return ReferenceEquals(this, other);
        }

        return IdComparer.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> other && Equals(other);

    public override int GetHashCode() =>
        HasId ? HashCode.Combine(GetType(), Id) : RuntimeHelpers.GetHashCode(this);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
}
