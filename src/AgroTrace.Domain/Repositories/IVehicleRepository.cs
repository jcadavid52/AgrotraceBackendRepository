using AgroTrace.Domain.Aggregates.Vehicles;

namespace AgroTrace.Domain.Repositories
{
    public interface IVehicleRepository : IRepository<Vehicle, int>
    {
        Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
