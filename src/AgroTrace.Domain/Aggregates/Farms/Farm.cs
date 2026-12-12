using AgroTrace.Domain.Aggregates.Farms.Events;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Farms
{
    public class Farm : AuditableAggregateRoot<Guid>
    {
        private Farm() { }
        private Farm(
            Guid Id,
            string Name,
            Location location,
            string Code
            ) : base(Id)
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new BusinessRuleException("NAME_FARM_REQUIRED", "El nombre de la finca es obligatorio.");

            if (location == null)
                throw new BusinessRuleException("LOCATION_FARM_REQUIRED", "La ubicación de la finca es obligatoria.");

            if (string.IsNullOrWhiteSpace(Code))
                throw new BusinessRuleException("CODE_FARM_REQUIRED", "El código de la finca es obligatorio.");

            this.Name = Name;
            this.Location = location;
            this.Code = Code;
        }

        public static Farm Create(
            Guid Id,
            string Name,
            Location location,
            string Code,
            IClock clock,
            string? CorrelationId
            )
        {
            var farm = new Farm(Id, Name, location, Code);
            farm.Raise(new FarmCreatedEvent(farm.Id, clock, CorrelationId, farm.Name, farm.Code));
            return farm;
        }

        public string Name { get; private set; } = default!;
        public Location Location { get; private set; } = default!;
        public string Code { get; private set; } = default!;

        private readonly List<Plot> _plots = new();
        public IReadOnlyCollection<Plot> Plots => _plots.AsReadOnly();

        private readonly List<Gang> _gangs = new();
        public IReadOnlyCollection<Gang> Gangs => _gangs.AsReadOnly();
    }
}
