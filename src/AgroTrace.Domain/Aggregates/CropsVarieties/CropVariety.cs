using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.CropsVarieties
{
    public class CropVariety : AuditableAggregateRoot<Guid>
    {
        private CropVariety()
        {
        }

        private CropVariety(
            Guid id,
            string name) : base(id)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            }

            Name = name;
        }

        public static CropVariety Create(
            Guid id,
            string name)
        {
            var cropVariety = new CropVariety(id, name);
            return cropVariety;
        }

        public string Name { get; private set; } = string.Empty;

        private readonly List<Plot> _plots = new();
        public IReadOnlyCollection<Plot> Plots => _plots.AsReadOnly();
    }
}
