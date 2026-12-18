using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public class ReadRepository<T, TId> : IReadRepository<T, TId>
    where T : class
    where TId : notnull
{
    protected readonly AgroTraceDbContext Context;

    public ReadRepository(AgroTraceDbContext context) => Context = context;

    protected DbSet<T> Set => Context.Set<T>();

    public virtual async Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default) =>
        await Set.FindAsync(new object[] { id }, cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default) =>
        await Specifications.SpecificationEvaluator.Apply(Set.AsNoTracking(), specification)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default) =>
        Specifications.SpecificationEvaluator.Apply(Set.AsNoTracking(), specification)
            .CountAsync(cancellationToken);

    public Task<bool> AnyAsync(
        ISpecification<T> specification,
        CancellationToken cancellationToken = default) =>
        Specifications.SpecificationEvaluator.Apply(Set.AsNoTracking(), specification)
            .AnyAsync(cancellationToken);
}
