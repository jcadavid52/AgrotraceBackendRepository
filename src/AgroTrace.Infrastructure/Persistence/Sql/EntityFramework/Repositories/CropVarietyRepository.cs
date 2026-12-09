using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class CropVarietyRepository : Repository<CropVariety, Guid>, ICropVarietyRepository
    {
        public CropVarietyRepository(AgroTraceDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(cropVariety => cropVariety.Id == id, cancellationToken);
    }
}
