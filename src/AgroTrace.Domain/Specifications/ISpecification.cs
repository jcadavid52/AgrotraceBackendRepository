using System.Linq.Expressions;

namespace AgroTrace.Domain.Specifications;

/// <summary>
/// Criterio de consulta tecnológicamente neutro: no expone IQueryable ni tipos de EF.
/// </summary>
public interface ISpecification<T>
{
    Expression<Func<T, bool>> Criteria { get; }

    IReadOnlyList<Expression<Func<T, object>>> Includes { get; }

    Expression<Func<T, object>>? OrderBy { get; }

    bool IsDescending { get; }

    int Skip { get; }

    int Take { get; }
}

public abstract class Specification<T> : ISpecification<T>
{
    protected Specification(Expression<Func<T, bool>> criteria) => Criteria = criteria;

    public Expression<Func<T, bool>> Criteria { get; }

    public IReadOnlyList<Expression<Func<T, object>>> Includes { get; protected init; } = Array.Empty<Expression<Func<T, object>>>();

    public Expression<Func<T, object>>? OrderBy { get; protected init; }

    public bool IsDescending { get; protected init; }

    public int Skip { get; protected init; }

    public int Take { get; protected init; }
}
