using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public class Repository<T, TId> : ReadRepository<T, TId>, IRepository<T, TId>
    where T : class
    where TId : notnull
{
    public Repository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
        return entity;
    }

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);
}
