using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.DestinationPlants;
using AgroTrace.Domain.Aggregates.Drivers;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Gangs.Entities;
using AgroTrace.Domain.Aggregates.Vehicles;
using AgroTrace.Domain.Common;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgroTrace.Tests.Support;

/// <summary>
/// Levanta la API con el entorno "Test" (appsettings.Test.json) y una base InMemory aislada por fabrica.
/// </summary>
public sealed class ApiTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PersistenceOptions:DatabaseMemoryName"] = $"AgroTraceTests-{Guid.NewGuid():N}"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.SchemeName,
                _ => { });
        });
    }

    /// <summary>
    /// Inserta una variedad de cultivo en la base InMemory de la fábrica, ya que el entorno Test
    /// no ejecuta los seeders (<c>AutomaticSeedData=false</c>).
    /// </summary>
    public async Task<Guid> SeedCropVarietyAsync(CropVarietyType type = CropVarietyType.Hass)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var cropVariety = CropVariety.Create($"Variedad {Guid.NewGuid():N}", type);

        context.CropVarieties.Add(cropVariety);
        await context.SaveChangesAsync();

        return cropVariety.Id;
    }

    /// <summary>
    /// Inserta un producto fertilizante en la base InMemory de la fábrica.
    /// </summary>
    public async Task<Guid> SeedFertilizerProductAsync(TypeFertilizer type = TypeFertilizer.Foliar)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var product = FertilizerProduct.Create($"Fertilizante {Guid.NewGuid():N}", type);

        context.FertilizerProducts.Add(product);
        await context.SaveChangesAsync();

        return product.Id;
    }

    /// <summary>
    /// Inserta una cuadrilla con supervisor y un operario activo en la base InMemory de la fábrica.
    /// </summary>
    public async Task<Guid> SeedGangAsync(Guid farmId)
    {
        var (gangId, _) = await SeedGangWithOperatorAsync(farmId);
        return gangId;
    }

    /// <summary>
    /// Inserta una cuadrilla con supervisor y un operario activo en la base InMemory de la fábrica.
    /// </summary>
    public async Task<(Guid GangId, Guid OperatorId)> SeedGangWithOperatorAsync(Guid farmId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();
        var gang = Gang.Create(
            $"GANG-{Guid.NewGuid():N}",
            $"Cuadrilla {Guid.NewGuid():N}",
            Supervisor.Create($"Supervisor {Guid.NewGuid():N}"),
            farmId,
            clock,
            null);

        var @operator = Operator.Create($"Operario {Guid.NewGuid():N}");
        gang.AddOperator(@operator);

        context.Gangs.Add(gang);
        await context.SaveChangesAsync();

        return (gang.Id, @operator.Id);
    }

    /// <summary>
    /// Inserta una cuadrilla inactiva (sin operarios) en la base InMemory de la fábrica.
    /// </summary>
    public async Task<Guid> SeedInactiveGangAsync(Guid farmId)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();
        var gang = Gang.Create(
            $"GANG-{Guid.NewGuid():N}",
            $"Cuadrilla {Guid.NewGuid():N}",
            Supervisor.Create($"Supervisor {Guid.NewGuid():N}"),
            farmId,
            clock,
            null);
        gang.Deactivate();

        context.Gangs.Add(gang);
        await context.SaveChangesAsync();

        return gang.Id;
    }

    public async Task<int> SeedVehicleAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var vehicle = Vehicle.Create(
            $"SENSOR-{Guid.NewGuid():N}",
            $"PLT-{Guid.NewGuid():N}".Substring(0, 12),
            $"Vehiculo {Guid.NewGuid():N}");

        context.Vehicles.Add(vehicle);
        await context.SaveChangesAsync();

        return vehicle.Id;
    }

    public async Task<int> SeedDriverAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var driver = Driver.Create($"Conductor {Guid.NewGuid():N}");

        context.Drivers.Add(driver);
        await context.SaveChangesAsync();

        return driver.Id;
    }

    public async Task<int> SeedDestinationPlantAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var plant = DestinationPlant.Create($"Planta {Guid.NewGuid():N}");

        context.DestinationPlants.Add(plant);
        await context.SaveChangesAsync();

        return plant.Id;
    }
}

