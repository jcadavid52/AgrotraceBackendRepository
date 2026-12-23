using AgroTrace.Domain.Aggregates.Gangs;

namespace AgroTrace.Domain.Repositories;

public interface IGangRepository : IRepository<Gang, Guid>
{
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
