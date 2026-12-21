using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Sensors
{
    public sealed class Sensor : AuditableAggregateRoot<string>
    {
        private Sensor() { }

        private Sensor(string id, string name) : base(id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new BusinessRuleException("SENSOR_ID_REQUIRED", "El identificador del sensor es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("SENSOR_NAME_REQUIRED", "El nombre del sensor es obligatorio.");
            }

            Name = name.Trim();
        }

        public static Sensor Create(string id, string name) => new(id, name);

        public string Name { get; private set; } = string.Empty;
    }
}
