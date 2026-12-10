using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class FertilizerProductRepository : Repository<FertilizerProduct, Guid>, IFertilizerProductRepository
    {
        public FertilizerProductRepository(AgroTraceDbContext context) : base(context)
        {
        }
    }
}
