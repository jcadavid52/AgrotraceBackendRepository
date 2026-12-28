using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using AgroTrace.Infrastructure.Caching.InMemory;
using AgroTrace.Infrastructure.Clock;
using AgroTrace.Infrastructure.Email.Logging;
using AgroTrace.Infrastructure.Persistence;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Interceptors;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Outbox;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgroTrace.Infrastructure;

/// <summary>
/// Registra solo adaptadores de salida, agrupados por capacidad y tecnología.
/// Los puertos de contexto HTTP (<see cref="ICurrentUser"/>, <see cref="ITenantProvider"/>,
/// <see cref="ICorrelationIdAccessor"/>) los registra la capa Api.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseOptions = configuration.GetSection(PersistenceOptions.SectionName).Get<PersistenceOptions>() ?? new PersistenceOptions();
        services.AddSingleton(databaseOptions);

        // Persistencia: SQL con EF Core (InMemory o SqlServer). Un adaptador NoSQL se registraría aquí.
        services.AddScoped<AuditAndOutboxInterceptor>();
        services.AddDbContext<AgroTraceDbContext>((serviceProvider, options) =>
        {
            if (databaseOptions.Provider == DatabaseProvider.InMemory)
            {
                options.UseInMemoryDatabase(databaseOptions.DatabaseMemoryName);
            }
            else
            {
                options.UseSqlServer(
                    databaseOptions.ConnectionString,
                    sql => sql.MigrationsAssembly(typeof(AgroTraceDbContext).Assembly.FullName));
            }

            options.AddInterceptors(serviceProvider.GetRequiredService<AuditAndOutboxInterceptor>());
        });

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AgroTraceDbContext>());
        services.AddScoped(typeof(IReadRepository<,>), typeof(ReadRepository<,>));
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        services.AddScoped<IFarmRepository, FarmRepository>();
        services.AddScoped<IPlotRepository, PlotRepository>();
        services.AddScoped<ICropVarietyRepository, CropVarietyRepository>();
        services.AddScoped<IFertilizerProductRepository, FertilizerProductRepository>();
        services.AddScoped<IApplicationFertilizerRepository, ApplicationFertilizerRepository>();
        services.AddScoped<IGangRepository, GangRepository>();
        services.AddScoped<IHarvestOrderRepository, HarvestOrderRepository>();
        services.AddScoped<ICargoManifestRepository, CargoManifestRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<IDestinationPlantRepository, DestinationPlantRepository>();
        services.AddScoped<ISensorRepository, SensorRepository>();
        services.AddScoped<ITelemetryRepository, TelemetryRepository>();
        services.AddScoped<IOutboxStore, OutboxStore>();
        services.AddScoped<IEventPublisher, OutboxEventPublisher>();
        services.AddScoped<IDatabaseHealth, DatabaseHealth>();
        services.AddScoped<IDataSeeder, FarmDataSeeder>();
        services.AddScoped<IDataSeeder, CropVarietyDataSeeder>();
        services.AddScoped<IDataSeeder, FertilizerProductDataSeeder>();
        services.AddScoped<IDataSeeder, GangDataSeeder>();
        services.AddScoped<IDataSeeder, SensorDataSeeder>();
        services.AddScoped<IDataSeeder, VehicleDataSeeder>();
        services.AddScoped<IDataSeeder, DriverDataSeeder>();
        services.AddScoped<IDataSeeder, DestinationPlantDataSeeder>();
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

        // Caché: en memoria del proceso. Redis se registraría aquí.
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        // Correo: adaptador de registro. SendGrid/SMTP se registrarían aquí.
        services.AddSingleton<IEmailSender, LoggingEmailSender>();

        // Reloj y zona horaria de negocio.
        var businessTimeOptions = configuration.GetSection(BusinessTimeOptions.SectionName).Get<BusinessTimeOptions>() ?? new BusinessTimeOptions();
        services.AddSingleton(businessTimeOptions);
        services.AddSingleton<IBusinessTimeZone, BusinessTimeZone>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
