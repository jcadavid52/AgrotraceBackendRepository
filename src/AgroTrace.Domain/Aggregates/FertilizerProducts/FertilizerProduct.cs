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
            string name,
            TypeFertilizer type) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("FERTILIZER_PRODUCT_NAME_REQUIRED", "El nombre del producto fertilizante es obligatorio.");
            }

            Name = name.Trim();
            Type = type;
        }

        public static FertilizerProduct Create(
            string name,
            TypeFertilizer type)
        {
            return new FertilizerProduct(name, type);
        }

        public string Name { get; private set; } = string.Empty;
        public TypeFertilizer Type { get; private set; }
    }
}
