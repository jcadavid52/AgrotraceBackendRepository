namespace AgroTrace.Domain.Repositories;

/// <summary>
/// Contrato de persistencia definido por el dominio. La implementación vive en Infrastructure.
/// </summary>
public interface IRepository<T, TId> : IReadRepository<T, TId>
    where T : class
    where TId : notnull
{
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    void Update(T entity);

    void Remove(T entity);
}
