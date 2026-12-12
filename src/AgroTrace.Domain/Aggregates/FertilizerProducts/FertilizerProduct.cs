using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.FertilizerProducts
{
    public class FertilizerProduct : AuditableAggregateRoot<Guid>
    {
        private FertilizerProduct()
        {
        }
        private FertilizerProduct(
            Guid id,
            string name,
            TypeFertilizer type) : base(id)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("FERTILIZER_PRODUCT_NAME_REQUIRED", "El nombre del producto fertilizante es obligatorio.");
            }

            Name = name.Trim();
            Type = type;
        }

        public static FertilizerProduct Create(
            Guid id,
            string name,
            TypeFertilizer type)
        {
            return new FertilizerProduct(id, name, type);
        }

        public string Name { get; private set; } = string.Empty;
        public TypeFertilizer Type { get; private set; }

        private readonly List<ApplicationFertilizer> _applicationsFertilizers = new();
        public IReadOnlyCollection<ApplicationFertilizer> ApplicationsFertilizers => _applicationsFertilizers.AsReadOnly();
    }
}
