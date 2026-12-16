namespace AgroTrace.Domain.Repositories;

public interface IGangRepository : IRepository<Aggregates.Gangs.Gang, Guid>
{
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
