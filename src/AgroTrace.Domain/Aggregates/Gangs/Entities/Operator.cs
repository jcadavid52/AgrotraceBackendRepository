using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Gangs.Entities
{
    public sealed class Operator : Entity<Guid>
    {
        private Operator() { }

        private Operator(string name) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("OPERATOR_NAME_REQUIRED", "El nombre del operario es requerido.");
            }

            Name = name.Trim();
            Active = true;
        }

        public static Operator Create(string name) => new(name);

        public void Deactivate() => Active = false;

        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
    }
}
