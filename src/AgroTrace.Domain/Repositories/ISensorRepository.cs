using AgroTrace.Domain.Aggregates.Sensors;

namespace AgroTrace.Domain.Repositories
{
    public interface ISensorRepository : IRepository<Sensor, string>
    {
        Task<bool> ExistsByIdAsync(string id, CancellationToken cancellationToken = default);
    }
}
