using AgroTrace.Application.Ports.Out;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class DatabaseHealth : IDatabaseHealth
{
    private readonly AppDbContext _context;

    public DatabaseHealth(AppDbContext context) => _context = context;

    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default) =>
        _context.Database.CanConnectAsync(cancellationToken);
}
