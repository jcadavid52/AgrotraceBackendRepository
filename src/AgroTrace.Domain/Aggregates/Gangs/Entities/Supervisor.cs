using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Gangs.Entities
{
    public sealed class Supervisor : Entity<Guid>
    {
        private Supervisor() { }

        private Supervisor(string name) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("SUPERVISOR_NAME_REQUIRED", "El nombre del supervisor es requerido.");
            }

            Name = name.Trim();
            Active = true;
        }

        public static Supervisor Create(string name) => new(name);

        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
    }
}
