using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class HarvestOrderRepository : Repository<HarvestOrder, Guid>, IHarvestOrderRepository
    {
        public HarvestOrderRepository(AgroTraceDbContext context) : base(context)
        {
        }

        public override async Task<HarvestOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Set
                .Include(order => order.HarvestCollections)
                .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
        }
    }
}
