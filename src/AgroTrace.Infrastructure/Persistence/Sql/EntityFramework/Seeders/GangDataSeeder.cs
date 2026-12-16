using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Operators;
using AgroTrace.Domain.Aggregates.Supervisors;
using AgroTrace.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders
{
    public class GangDataSeeder : IDataSeeder
    {
        private readonly AgroTraceDbContext _context;
        private readonly ILogger<GangDataSeeder> _logger;
        private readonly IClock _clock;

        public GangDataSeeder(
            AgroTraceDbContext context,
            ILogger<GangDataSeeder> logger,
            IClock clock)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if (await _context.Gangs.AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Gangs already seeded.");
                return;
            }

            var farm = await _context.Farms.FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("No farms found in the database.");

            // Supervisor y operarios son entidades del agregado Gang: se crean aqui
            // y se persisten junto con la raiz, sin repositorios propios.
            var supervisor = Supervisor.Create("Juan Pérez");
            var gang = Gang.Create("Gang-123", "Gang A", supervisor, farm.Id, _clock, null);

            gang.AddOperator(Operator.Create("Ana López"));
            gang.AddOperator(Operator.Create("Carlos Ruiz"));

            await _context.Gangs.AddAsync(gang, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
