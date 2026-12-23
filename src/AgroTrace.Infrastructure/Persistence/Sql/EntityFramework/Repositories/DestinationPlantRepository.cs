using AgroTrace.Domain.Aggregates.DestinationPlants;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class DestinationPlantRepository : Repository<DestinationPlant, int>, IDestinationPlantRepository
{
    public DestinationPlantRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(plant => plant.Id == id, cancellationToken);
}
