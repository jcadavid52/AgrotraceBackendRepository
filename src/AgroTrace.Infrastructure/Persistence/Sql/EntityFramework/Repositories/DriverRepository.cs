using AgroTrace.Domain.Aggregates.Drivers;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class DriverRepository : Repository<Driver, int>, IDriverRepository
{
    public DriverRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(driver => driver.Id == id, cancellationToken);
}
