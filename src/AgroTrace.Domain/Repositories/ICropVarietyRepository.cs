using AgroTrace.Domain.Aggregates.CropsVarieties;

namespace AgroTrace.Domain.Repositories
{
    public interface ICropVarietyRepository : IRepository<CropVariety, Guid>
    {
        Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
