using AgroTrace.Domain.Aggregates.Plots;

namespace AgroTrace.Domain.Repositories
{
    public interface IPlotRepository : IRepository<Plot, Guid>
    {
        Task<bool> ExistsWithCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<Guid>> GetIdsFarmByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    }
}
