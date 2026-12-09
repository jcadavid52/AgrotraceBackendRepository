using AgroTrace.Domain.Aggregates.Farms;

namespace AgroTrace.Domain.Repositories
{
    public interface IFarmRepository : IRepository<Farm, Guid>
    {
        Task<bool> ExistsWithNameAndCodeAsync(string name, string code, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
