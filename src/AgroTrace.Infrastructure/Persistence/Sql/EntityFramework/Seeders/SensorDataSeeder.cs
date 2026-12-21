using AgroTrace.Domain.Aggregates.Sensors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class SensorDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly ILogger<SensorDataSeeder> _logger;

    public SensorDataSeeder(AgroTraceDbContext context, ILogger<SensorDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Sensors.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Sensors already seeded.");
            return;
        }

        var sensors = new[]
        {
            Sensor.Create("SENSOR-TC-001", "Sensor de temperatura 1"),
            Sensor.Create("SENSOR-TC-002", "Sensor de temperatura 2"),
            Sensor.Create("SENSOR-TC-003", "Sensor de temperatura 3")
        };

        foreach (var sensor in sensors)
        {
            _logger.LogInformation("Seeding sensor id: {SensorId}", sensor.Id);
        }

        await _context.Sensors.AddRangeAsync(sensors, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
