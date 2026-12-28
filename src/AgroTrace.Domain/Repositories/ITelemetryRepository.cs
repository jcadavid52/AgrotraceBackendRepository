using AgroTrace.Domain.Aggregates.Telemetries;

namespace AgroTrace.Domain.Repositories
{
    public interface ITelemetryRepository : IRepository<Telemetry, Guid>
    {
    }
}
