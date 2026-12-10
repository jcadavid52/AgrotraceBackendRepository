using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class ApplicationFertilizerRepository : Repository<ApplicationFertilizer, Guid>, IApplicationFertilizerRepository
    {
        public ApplicationFertilizerRepository(AgroTraceDbContext context) : base(context)
        {
        }
    }
}
