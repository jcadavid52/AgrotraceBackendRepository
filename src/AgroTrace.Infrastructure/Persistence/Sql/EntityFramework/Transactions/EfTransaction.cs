using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Transactions;

public sealed class EfTransaction : ITransaction
{
    private readonly IDbContextTransaction _transaction;

    public EfTransaction(IDbContextTransaction transaction) => _transaction = transaction;

    public Task CommitAsync(CancellationToken cancellationToken = default) => _transaction.CommitAsync(cancellationToken);

    public Task RollbackAsync(CancellationToken cancellationToken = default) => _transaction.RollbackAsync(cancellationToken);

    public async ValueTask DisposeAsync() => await _transaction.DisposeAsync();
}

/// <summary>El proveedor InMemory de EF no soporta transacciones.</summary>
public sealed class NoOpTransaction : ITransaction
{
    public static readonly NoOpTransaction Instance = new();

    private NoOpTransaction()
    {
    }

    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
