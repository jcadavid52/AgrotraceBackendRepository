using AgroTrace.Domain.Aggregates.Plots;

namespace AgroTrace.Domain.Repositories
{
    public interface IPlotRepository : IRepository<Plot, Guid>
    {
        Task<bool> ExistsWithCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Plot?> GetByIdWithApplicationFertilizersAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
