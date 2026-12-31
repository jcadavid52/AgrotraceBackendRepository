using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.HarvestsOrders;

namespace AgroTrace.Domain.Repositories;

public interface IHarvestOrderRepository : IRepository<HarvestOrder, Guid>
{
    Task<IReadOnlyCollection<HarvestOrder>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CropVarietyType>> GetVarietyTypesByHarvestOrderIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
