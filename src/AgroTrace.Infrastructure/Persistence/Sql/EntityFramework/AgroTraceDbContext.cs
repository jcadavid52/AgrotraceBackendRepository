using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Transactions;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class AgroTraceDbContext : DbContext, IUnitOfWork
{
    public AgroTraceDbContext(DbContextOptions<AgroTraceDbContext> options) : base(options)
    {
    }

    public DbSet<SampleItem> SampleItems => Set<SampleItem>();

    public DbSet<Farm> Farms => Set<Farm>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgroTraceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // El estado rastreado está obsoleto: se descarta antes de que el reintento lea de nuevo.
            ChangeTracker.Clear();
            throw new ConcurrencyConflictException(exception);
        }
    }

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.IsInMemory())
        {
            return NoOpTransaction.Instance;
        }

        var transaction = await Database.BeginTransactionAsync(cancellationToken);
        return new EfTransaction(transaction);
    }
}
