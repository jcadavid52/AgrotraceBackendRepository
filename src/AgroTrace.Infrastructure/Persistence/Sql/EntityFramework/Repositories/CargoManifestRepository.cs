using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class CargoManifestRepository : Repository<CargoManifest, Guid>, ICargoManifestRepository
{
    public CargoManifestRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public override async Task<CargoManifest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Set
            .Include(manifest => manifest.Telemetries)
            .FirstOrDefaultAsync(manifest => manifest.Id == id, cancellationToken);
    }

    public async Task<Guid?> GetActiveCargoManifestIdAsync(CancellationToken cancellationToken = default)
    {
        var id = await Set
            .AsNoTracking()
            .Where(manifest => manifest.Status == CargoManifestStatus.InProgress)
            .OrderByDescending(manifest => manifest.ScheduledDeparture)
            .Select(manifest => manifest.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return id == Guid.Empty ? null : id;
    }

    public async Task<bool> HasManifestForHarvestOrderAsync(
        Guid harvestOrderId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .AsNoTracking()
            .AnyAsync(manifest => manifest.HarvestOrderIds.Contains(harvestOrderId), cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetAssignedHarvestOrderIdsAsync(
        IReadOnlyCollection<Guid> harvestOrderIds,
        CancellationToken cancellationToken = default)
    {
        if (harvestOrderIds.Count == 0)
        {
            return Array.Empty<Guid>();
        }

        // Se proyecta solo la columna de identificadores y se filtra en memoria para que
        // la consulta funcione igual con SQL Server (OPENJSON) y con el proveedor InMemory.
        var assignedIdsByManifest = await Set
            .AsNoTracking()
            .Select(manifest => manifest.HarvestOrderIds)
            .ToListAsync(cancellationToken);

        return assignedIdsByManifest
            .SelectMany(ids => ids)
            .Intersect(harvestOrderIds)
            .Distinct()
            .ToArray();
    }
}
