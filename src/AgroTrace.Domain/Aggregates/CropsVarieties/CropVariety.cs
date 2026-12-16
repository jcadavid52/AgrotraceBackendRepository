using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CropsVarieties
{
    public class CropVariety : AuditableAggregateRoot<Guid>
    {
        private CropVariety()
        {
        }

        private CropVariety(
            string name) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }

            Name = name;
        }

        public static CropVariety Create(
            string name)
        {
            var cropVariety = new CropVariety(name);
            return cropVariety;
        }

        public string Name { get; private set; } = string.Empty;
    }
}
