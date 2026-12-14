using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using AgroTrace.Domain.Aggregates.Gangs.Entities;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders
{
    public class OperatorDataSeeder : IDataSeeder
    {
        private readonly AgroTraceDbContext _context;
        private readonly ILogger<OperatorDataSeeder> _logger;

        public OperatorDataSeeder(
            AgroTraceDbContext context,
            ILogger<OperatorDataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if ((await _context.Operators.AnyAsync()))
            {
                _logger.LogInformation("Operators already seeded.");
                return;
            }

            var operatorItem = Operator.Create("John Doe");
            await _context.Operators.AddAsync(operatorItem, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
