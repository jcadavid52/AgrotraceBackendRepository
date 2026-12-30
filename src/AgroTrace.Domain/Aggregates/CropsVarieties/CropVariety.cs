using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CropsVarieties
{
    public class CropVariety : AuditableAggregateRoot<Guid>
    {
        private CropVariety()
        {
        }

        private CropVariety(
            string name,
            CropVarietyType type) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }

            Name = name;
            Type = type;
        }

        public static CropVariety Create(
            string name,
            CropVarietyType type)
        {
            var cropVariety = new CropVariety(name, type);
            return cropVariety;
        }

        public string Name { get; private set; } = string.Empty;
        public CropVarietyType Type { get; private set; }
    }
}
