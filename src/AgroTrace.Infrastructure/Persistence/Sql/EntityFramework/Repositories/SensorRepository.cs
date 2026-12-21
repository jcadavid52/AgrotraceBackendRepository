using AgroTrace.Domain.Aggregates.Sensors;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class SensorRepository : Repository<Sensor, string>, ISensorRepository
{
    public SensorRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByIdAsync(string id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(sensor => sensor.Id == id, cancellationToken);
}
