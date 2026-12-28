using AgroTrace.Domain.Aggregates.Telemetries;
using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class TelemetryRepository : Repository<Telemetry, Guid>, ITelemetryRepository
{
    public TelemetryRepository(AgroTraceDbContext context) : base(context)
    {
    }
}
