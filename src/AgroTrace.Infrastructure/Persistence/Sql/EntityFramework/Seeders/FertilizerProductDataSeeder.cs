using AgroTrace.Domain.Aggregates.FertilizerProducts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders
{
    public class FertilizerProductDataSeeder : IDataSeeder
    {
        private readonly AgroTraceDbContext _context;
        private readonly ILogger<FertilizerProductDataSeeder> _logger;

        public FertilizerProductDataSeeder(
            AgroTraceDbContext context,
            ILogger<FertilizerProductDataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            if (await _context.FertilizerProducts.AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Fertilizer products already seeded.");
                return;
            }

            var products = new[]
            {
                FertilizerProduct.Create(Guid.NewGuid(), "Nutribalance Foliar", TypeFertilizer.Foliar),
                FertilizerProduct.Create(Guid.NewGuid(), "AgroRoot Edáfico", TypeFertilizer.Edaphic),
                FertilizerProduct.Create(Guid.NewGuid(), "BioCompost Orgánico", TypeFertilizer.Organic),
                FertilizerProduct.Create(Guid.NewGuid(), "MicroGrow Biológico", TypeFertilizer.Biological),
                FertilizerProduct.Create(Guid.NewGuid(), "FertiDrip Fertirriego", TypeFertilizer.Fertigation)
            };

            foreach (var product in products)
            {
                _logger.LogInformation("Seeding fertilizer product id: {FertilizerProductId}", product.Id);
            }

            await _context.FertilizerProducts.AddRangeAsync(products, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
