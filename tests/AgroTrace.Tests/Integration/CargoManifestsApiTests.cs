using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.CargoManifests;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.HarvestsOrders;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.CargoManifests.CreateCargoManifest;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Common;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using AgroTrace.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class CargoManifestsApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;
    private readonly IBusinessTimeZone _businessTimeZone;

    public CargoManifestsApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _businessTimeZone = factory.Services.GetRequiredService<IBusinessTimeZone>();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201AndPersistsManifest()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        await RegisterCollectionAsync(harvestOrderId, operatorId, crates: 10, weight: 200m);

        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();

        var request = NewRequest(farmId, vehicleId, driverId, destinationPlantId, new[] { harvestOrderId });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateCargoManifestResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.Code.ShouldStartWith("MAN-");
        created.ScheduledDeparture.ShouldBe(_businessTimeZone.ToDateTimeOffset(request.DateScheduledDeparture, request.TimeScheduledDeparture));
        created.Status.ShouldBe(CargoManifestStatus.InProgress);
        created.ColdChainStatus.ShouldBe(CargoManifestColdChainStatus.Stable);
        created.TotalShippedWeight.ShouldBe(200m);
        created.TotalShippedCrates.ShouldBe(10);
        created.MinTemperatureCelsius.ShouldBe(request.MinTemperatureCelsius);
        created.MaxTemperatureCelsius.ShouldBe(request.MaxTemperatureCelsius);
        created.FarmId.ShouldBe(farmId);
        created.VehicleId.ShouldBe(vehicleId);
        created.DriverId.ShouldBe(driverId);
        created.DestinationPlantId.ShouldBe(destinationPlantId);
        created.HarvestOrderIds.ShouldContain(harvestOrderId);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var persisted = await context.CargoManifests.SingleAsync(m => m.Id == created.Id);
        persisted.Status.ShouldBe(CargoManifestStatus.InProgress);
        persisted.TotalShippedWeight.ShouldBe(200m);
        persisted.TotalShippedCrates.ShouldBe(10);
    }

    [Fact]
    public async Task Post_UnknownFarm_Returns404WithCode()
    {
        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var request = NewRequest(Guid.NewGuid(), vehicleId, driverId, destinationPlantId, new[] { Guid.NewGuid() });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("FARM_NOT_FOUND");
    }

    [Fact]
    public async Task Post_UnknownHarvestOrder_Returns404WithCode()
    {
        var farmId = await CreateFarmAsync();
        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var request = NewRequest(farmId, vehicleId, driverId, destinationPlantId, new[] { Guid.NewGuid() });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("HARVEST_ORDERS_NOT_FOUND");
    }

    [Fact]
    public async Task Post_HarvestOrderWithoutCollections_Returns409WithCode()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, _) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId); // no collections

        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var request = NewRequest(farmId, vehicleId, driverId, destinationPlantId, new[] { harvestOrderId });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("HARVEST_ORDER_WITHOUT_COLLECTIONS");
    }

    [Fact]
    public async Task Post_HarvestOrderFromDifferentFarm_Returns409WithCode()
    {
        var farmA = await CreateFarmAsync();
        var farmB = await CreateFarmAsync();
        var plotA = await CreatePlotAsync(farmA);
        var (gangA, operatorA) = await _factory.SeedGangWithOperatorAsync(farmA);
        var harvestOrderId = await CreateHarvestOrderAsync(plotA, gangA);
        await RegisterCollectionAsync(harvestOrderId, operatorA, 5, 100m);

        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        // manifest targets farmB but order belongs to farmA
        var request = NewRequest(farmB, vehicleId, driverId, destinationPlantId, new[] { harvestOrderId });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("HARVEST_ORDER_FARM_MISMATCH");
    }

    [Fact]
    public async Task Post_HarvestOrderAlreadyAssigned_Returns409WithCode()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        await RegisterCollectionAsync(harvestOrderId, operatorId, 5, 100m);

        var vehicleId1 = await _factory.SeedVehicleAsync();
        var driverId1 = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var request1 = NewRequest(farmId, vehicleId1, driverId1, destinationPlantId, new[] { harvestOrderId });
        var first = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request1);
        first.StatusCode.ShouldBe(HttpStatusCode.Created);

        var vehicleId2 = await _factory.SeedVehicleAsync();
        var driverId2 = await _factory.SeedDriverAsync();
        var request2 = NewRequest(farmId, vehicleId2, driverId2, destinationPlantId, new[] { harvestOrderId });
        var second = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request2);

        second.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await second.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("HARVEST_ORDER_ALREADY_ASSIGNED_TO_MANIFEST");
    }

    [Fact]
    public async Task Post_DuplicateHarvestOrderIds_Returns400()
    {
        var farmId = await CreateFarmAsync();
        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var id = Guid.NewGuid();
        var request = NewRequest(farmId, vehicleId, driverId, destinationPlantId, new[] { id, id });

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_InvalidTemperatureRange_Returns422FromDomain()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        await RegisterCollectionAsync(harvestOrderId, operatorId, 5, 100m);

        var vehicleId = await _factory.SeedVehicleAsync();
        var driverId = await _factory.SeedDriverAsync();
        var destinationPlantId = await _factory.SeedDestinationPlantAsync();
        var request = NewRequest(farmId, vehicleId, driverId, destinationPlantId, new[] { harvestOrderId }) with
        {
            MinTemperatureCelsius = 10m,
            MaxTemperatureCelsius = 2m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("CARGO_MANIFEST_TEMPERATURE_RANGE_INVALID");
    }

    [Fact]
    public async Task Post_EmptyHarvestOrderIds_Returns400()
    {
        var request = new CreateCargoManifestRequest(
            new DateOnly(2026, 12, 25),
            new TimeOnly(8, 0, 0),
            2m, 8m, null,
            Guid.NewGuid(), 1, 1, 1,
            Array.Empty<Guid>());

        var response = await _client.PostAsJsonAsync("/api/v1/cargo-manifests", request);
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private async Task<Guid> CreateFarmAsync()
    {
        var request = new CreateFarmRequest(
            $"Granja {Guid.NewGuid():N}",
            $"GR-{Guid.NewGuid():N}",
            new CreateFarmLocationRequest(4.6, -74.1, 2600, "Vereda Chapinero"));
        var response = await _client.PostAsJsonAsync("/api/v1/farms", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var farm = await response.Content.ReadFromJsonAsync<CreateFarmResult>(TestJson.Options);
        farm.ShouldNotBeNull();
        return farm.Id;
    }

    private async Task<Guid> CreatePlotAsync(Guid farmId)
    {
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest($"PARCELA-{Guid.NewGuid():N}", cropVarietyId, 2.5m);
        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var plot = await response.Content.ReadFromJsonAsync<CreatePlotResult>(TestJson.Options);
        plot.ShouldNotBeNull();
        return plot.Id;
    }

    private async Task<Guid> CreateHarvestOrderAsync(Guid plotId, Guid gangId)
    {
        var request = new CreateHarvestOrderRequest(
            new DateOnly(2026, 12, 20),
            new TimeOnly(8, 30, 0),
            1500m,
            "Cosecha programada",
            CutType.FIRST_EXPORT,
            gangId);
        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateHarvestOrderResult>(TestJson.Options);
        created.ShouldNotBeNull();
        return created.Id;
    }

    private async Task RegisterCollectionAsync(Guid harvestOrderId, Guid operatorId, int crates, decimal weight)
    {
        var request = new RegisterHarvestCollectionRequest(operatorId, crates, weight, new DateOnly(2026, 12, 21), new TimeOnly(9, 0, 0));
        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    private static CreateCargoManifestRequest NewRequest(
        Guid farmId, int vehicleId, int driverId, int destinationPlantId, IReadOnlyCollection<Guid> harvestOrderIds) =>
        new(
            new DateOnly(2026, 12, 25),
            new TimeOnly(8, 0, 0),
            2m,
            8m,
            "Carga refrigerada",
            farmId,
            vehicleId,
            driverId,
            destinationPlantId,
            harvestOrderIds);
}
