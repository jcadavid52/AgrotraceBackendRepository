using AgroTrace.Domain.Aggregates.CargoManifests;

namespace AgroTrace.Domain.Repositories
{
    public interface ICargoManifestRepository : IRepository<CargoManifest, Guid>
    {
        Task<bool> HasManifestForHarvestOrderAsync(Guid harvestOrderId, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<Guid>> GetAssignedHarvestOrderIdsAsync(IReadOnlyCollection<Guid> harvestOrderIds, CancellationToken cancellationToken = default);
    }
}
