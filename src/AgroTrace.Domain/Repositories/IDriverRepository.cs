using AgroTrace.Domain.Aggregates.Drivers;

namespace AgroTrace.Domain.Repositories
{
    public interface IDriverRepository : IRepository<Driver, int>
    {
        Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
