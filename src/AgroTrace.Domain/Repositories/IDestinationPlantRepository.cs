using AgroTrace.Domain.Aggregates.DestinationPlants;

namespace AgroTrace.Domain.Repositories
{
    public interface IDestinationPlantRepository : IRepository<DestinationPlant, int>
    {
        Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
