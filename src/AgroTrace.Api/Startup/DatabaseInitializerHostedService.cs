using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

namespace AgroTrace.Api.Startup;

/// <summary>Adaptador de entrada: ejecuta la inicialización de la BD al arrancar la aplicación.</summary>
public sealed class DatabaseInitializerHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DatabaseInitializerHostedService(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
        await initializer.InitializeAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
