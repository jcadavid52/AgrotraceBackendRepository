using AgroTrace.Domain.Aggregates.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class VehicleDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly ILogger<VehicleDataSeeder> _logger;

    public VehicleDataSeeder(AgroTraceDbContext context, ILogger<VehicleDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Vehicles.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Vehicles already seeded.");
            return;
        }

        var vehicles = new[]
        {
            Vehicle.Create("SENSOR-TC-001", "ABC-123", "Camión Refrigerado 1"),
            Vehicle.Create("SENSOR-TC-002", "DEF-456", "Camión Refrigerado 2"),
            Vehicle.Create("SENSOR-TC-003", "GHI-789", "Camión Refrigerado 3")
        };

        foreach (var vehicle in vehicles)
        {
            _logger.LogInformation("Seeding vehicle: {VehicleName} ({LicensePlate})", vehicle.Name, vehicle.LicensePlate);
        }

        await _context.Vehicles.AddRangeAsync(vehicles, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
