using AgroTrace.Application.Ports.Out;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class DatabaseHealth : IDatabaseHealth
{
    private readonly AgroTraceDbContext _context;

    public DatabaseHealth(AgroTraceDbContext context) => _context = context;

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default) =>
        _context.Database.CanConnectAsync(cancellationToken);
}
