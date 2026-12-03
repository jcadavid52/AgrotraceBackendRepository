namespace AgroTrace.Domain.Repositories;

public interface IReadRepository<T, TId>
    where T : class
    where TId : notnull
{
    Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ListAsync(
        Specifications.ISpecification<T> specification,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Specifications.ISpecification<T> specification,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Specifications.ISpecification<T> specification,
        CancellationToken cancellationToken = default);
}
