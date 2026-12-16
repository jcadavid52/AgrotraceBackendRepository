using AgroTrace.Domain.Aggregates.Farms.Events;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Farms
{
    public class Farm : AuditableAggregateRoot<Guid>
    {
        private Farm() { }
        private Farm(
            Guid Id,
            string name,
            Location location,
            string code
            ) : base(Id)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessRuleException("NAME_FARM_REQUIRED", "El nombre de la finca es obligatorio.");

            if (location == null)
                throw new BusinessRuleException("LOCATION_FARM_REQUIRED", "La ubicación de la finca es obligatoria.");

            if (string.IsNullOrWhiteSpace(code))
                throw new BusinessRuleException("CODE_FARM_REQUIRED", "El código de la finca es obligatorio.");

            this.Name = name;
            this.Location = location;
            this.Code = code;
        }

        public static Farm Create(
            Guid Id,
            string name,
            Location location,
            string code,
            IClock clock,
            string? correlationId
            )
        {
            var farm = new Farm(Id, name, location, code);
            farm.Raise(new FarmCreatedEvent(farm.Id, clock, correlationId, farm.Name, farm.Code));
            return farm;
        }

        public string Name { get; private set; } = default!;
        public Location Location { get; private set; } = default!;
        public string Code { get; private set; } = default!;
    }
}
