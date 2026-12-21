using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Drivers
{
    public sealed class Driver : AuditableAggregateRoot<int>
    {
        private Driver() { }

        private Driver(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("DRIVER_NAME_REQUIRED", "El nombre del conductor es obligatorio.");
            }

            Name = name.Trim();
        }

        public static Driver Create(string name) => new(name);

        public string Name { get; private set; } = string.Empty;
    }
}
