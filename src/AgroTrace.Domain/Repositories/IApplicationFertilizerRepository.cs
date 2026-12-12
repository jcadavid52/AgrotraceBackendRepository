using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;

namespace AgroTrace.Domain.Repositories
{
    public interface IApplicationFertilizerRepository : IRepository<ApplicationFertilizer, Guid>
    {
        Task<IEnumerable<ApplicationFertilizer>> GetDateTimeFinishGracePeriodByPlotIdAsync(Guid plotId, CancellationToken cancellationToken = default);
    }
}
