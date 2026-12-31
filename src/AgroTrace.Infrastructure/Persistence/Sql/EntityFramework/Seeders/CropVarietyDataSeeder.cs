using AgroTrace.Domain.Aggregates.CropsVarieties;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders
{
    public class CropVarietyDataSeeder : IDataSeeder
    {
        private readonly AgroTraceDbContext _context;
        private readonly ILogger<CropVarietyDataSeeder> _logger;

        public CropVarietyDataSeeder(
            AgroTraceDbContext context,
            ILogger<CropVarietyDataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if ((await _context.CropVarieties.AnyAsync()))
            {
                _logger.LogInformation("Crop varieties already seeded.");
                return;
            }

            var hass = CropVariety.Create("Aguacate Hass", CropVarietyType.Hass);
            _logger.LogInformation("Seeding crop variety id: {CropVarietyId}", hass.Id);
            var gulupa = CropVariety.Create("Aguacate Gulupa", CropVarietyType.Gulupa);
            _logger.LogInformation("Seeding crop variety id: {CropVarietyId}", gulupa.Id);

            await _context.Set<CropVariety>().AddRangeAsync(hass, gulupa);
            await _context.SaveChangesAsync(cancellationToken);

        }
    }
}
