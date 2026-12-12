using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using AgroTrace.Domain.Aggregates.Gangs.Entities;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders
{
    public class SupervisorDataSeeder : IDataSeeder
    {
        private readonly AgroTraceDbContext _context;
        private readonly ILogger<SupervisorDataSeeder> _logger;

        public SupervisorDataSeeder(
            AgroTraceDbContext context,
            ILogger<SupervisorDataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if ((await _context.Supervisors.AnyAsync()))
            {
                _logger.LogInformation("Supervisors already seeded.");
                return;
            }

            var supervisor = Supervisor.Create("John Doe");
            await _context.Supervisors.AddAsync(supervisor, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
