using AgroTrace.Application.Ports.Out;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AgroTrace.Api.HealthChecks;

public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly IDatabaseHealth _databaseHealth;

    public DatabaseHealthCheck(IDatabaseHealth databaseHealth) => _databaseHealth = databaseHealth;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _databaseHealth.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("Base de datos disponible")
                : HealthCheckResult.Unhealthy("No se pudo conectar con la base de datos");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("No se pudo conectar con la base de datos", exception);
        }
    }
}
