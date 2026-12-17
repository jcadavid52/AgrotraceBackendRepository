using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;

namespace AgroTrace.Domain.Repositories
{
    public interface IApplicationFertilizerRepository : IRepository<ApplicationFertilizer, Guid>
    {
        Task<RestrictiveInputDetailDto?> GetRestrictiveByPlotAsync(
        Guid plotId, DateOnly date, CancellationToken cancellationToken = default);
    }
}
