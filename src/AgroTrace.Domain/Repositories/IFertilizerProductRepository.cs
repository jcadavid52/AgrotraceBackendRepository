using AgroTrace.Domain.Aggregates.FertilizerProducts;

namespace AgroTrace.Domain.Repositories
{
    public interface IFertilizerProductRepository : IRepository<FertilizerProduct, Guid>
    {
    }
}
