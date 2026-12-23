using AgroTrace.Domain.Aggregates.Vehicles;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public sealed class VehicleRepository : Repository<Vehicle, int>, IVehicleRepository
{
    public VehicleRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(vehicle => vehicle.Id == id, cancellationToken);
}
