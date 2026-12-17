using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class GangRepository : Repository<Gang, Guid>, IGangRepository
    {
        public GangRepository(AgroTraceDbContext context) : base(context)
        {
        }

        public override async Task<Gang?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Set
                .Include(gang => gang.Operators)
                .FirstOrDefaultAsync(gang => gang.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Set.AnyAsync(gang => gang.Id == id, cancellationToken);
        }
    }
}
