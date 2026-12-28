using AgroTrace.Application.Exceptions;
using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.DestinationPlants;
using AgroTrace.Domain.Aggregates.Drivers;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Aggregates.Sensors;
using AgroTrace.Domain.Aggregates.Telemetries;
using AgroTrace.Domain.Aggregates.Vehicles;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Repositories;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Transactions;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class AgroTraceDbContext : DbContext, IUnitOfWork
{
    public AgroTraceDbContext(DbContextOptions<AgroTraceDbContext> options) : base(options)
    {
    }

    public DbSet<Farm> Farms => Set<Farm>();
    public DbSet<Plot> Plots => Set<Plot>();
    public DbSet<CropVariety> CropVarieties => Set<CropVariety>();
    public DbSet<FertilizerProduct> FertilizerProducts => Set<FertilizerProduct>();
    public DbSet<ApplicationFertilizer> ApplicationsFertilizers => Set<ApplicationFertilizer>();
    public DbSet<HarvestOrder> HarvestOrders => Set<HarvestOrder>();

    public DbSet<Gang> Gangs => Set<Gang>();
    public DbSet<CargoManifest> CargoManifests => Set<CargoManifest>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<DestinationPlant> DestinationPlants => Set<DestinationPlant>();
    public DbSet<Sensor> Sensors => Set<Sensor>();
    public DbSet<Telemetry> Telemetries => Set<Telemetry>();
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
        catch (DbUpdateException ex)
        {
            throw new RepositoryException("An error occurred while saving changes to the database.", ex);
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
