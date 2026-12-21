using AgroTrace.Domain.Aggregates.DestinationPlants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class DestinationPlantDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly ILogger<DestinationPlantDataSeeder> _logger;

    public DestinationPlantDataSeeder(AgroTraceDbContext context, ILogger<DestinationPlantDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.DestinationPlants.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Destination plants already seeded.");
            return;
        }

        var plants = new[]
        {
            DestinationPlant.Create("Planta Exportadora Bogotá"),
            DestinationPlant.Create("Planta Exportadora Medellín")
        };

        foreach (var plant in plants)
        {
            _logger.LogInformation("Seeding destination plant: {PlantName}", plant.Name);
        }

        await _context.DestinationPlants.AddRangeAsync(plants, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
