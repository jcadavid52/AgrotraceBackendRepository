using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.DestinationPlants
{
    public sealed class DestinationPlant : AuditableAggregateRoot<int>
    {
        private DestinationPlant() { }

        private DestinationPlant(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("DESTINATION_PLANT_NAME_REQUIRED", "El nombre de la planta es obligatorio.");
            }

            Name = name.Trim();
        }

        public static DestinationPlant Create(string name) => new(name);

        public string Name { get; private set; } = string.Empty;
    }
}
