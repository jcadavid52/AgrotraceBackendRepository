using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.HarvestsOrders;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Common;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using AgroTrace.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class HarvestCollectionsApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;
    private readonly IBusinessTimeZone _businessTimeZone;

    public HarvestCollectionsApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _businessTimeZone = factory.Services.GetRequiredService<IBusinessTimeZone>();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201PersistsCollectionAndUpdatesCumulative()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        var request = NewRequest(operatorId);

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<RegisterHarvestCollectionResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.HarvestOrderId.ShouldBe(harvestOrderId);
        created.OperatorId.ShouldBe(operatorId);
        created.DateTimeCollection.ShouldBe(_businessTimeZone.ToDateTimeOffset(request.DateCollection, request.TimeCollection));
        created.QuantityCrates.ShouldBe(request.QuantityCrates);
        created.WeightKilograms.ShouldBe(request.WeightKilograms);
        created.CumulativeKilograms.ShouldBe(request.WeightKilograms);
        created.AcumulateCrates.ShouldBe(request.QuantityCrates);
        created.RemainingKilograms.ShouldBe(1500m - request.WeightKilograms);
        created.EstimatedGoalKilograms.ShouldBe(1500m);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        var order = await context.HarvestOrders.Include(o => o.HarvestCollections)
            .SingleAsync(o => o.Id == harvestOrderId);
        order.CumulativeKilograms.ShouldBe(request.WeightKilograms);
        order.HarvestCollections.Count.ShouldBe(1);
        order.HarvestCollections.Single().OperatorId.ShouldBe(operatorId);
    }

    [Fact]
    public async Task Post_UnknownHarvestOrder_Returns404WithCode()
    {
        var request = NewRequest(Guid.NewGuid());

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{Guid.NewGuid()}/collections", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("HARVEST_ORDER_NOT_FOUND");
    }

    [Fact]
    public async Task Post_OperatorNotInGang_Returns404WithCode()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, _) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        var request = NewRequest(Guid.NewGuid());

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("OPERATOR_NOT_FOUND_IN_GANG");
    }

    [Fact]
    public async Task Post_InactiveGang_Returns422WithCode()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedInactiveGangAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        var request = NewRequest(Guid.NewGuid());

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("GANG_INACTIVE");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_NonPositiveQuantityCrates_Returns400(int quantityCrates)
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        var request = NewRequest(operatorId) with { QuantityCrates = quantityCrates };

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_NonPositiveWeightKilograms_Returns400(double weightKilograms)
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var (gangId, operatorId) = await _factory.SeedGangWithOperatorAsync(farmId);
        var harvestOrderId = await CreateHarvestOrderAsync(plotId, gangId);
        var request = NewRequest(operatorId) with { WeightKilograms = (decimal)weightKilograms };

        var response = await _client.PostAsJsonAsync($"/api/v1/harvest-orders/{harvestOrderId}/collections", request);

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

    private static RegisterHarvestCollectionRequest NewRequest(Guid operatorId) =>
        new(
            operatorId,
            10,
            200m,
            new DateOnly(2026, 12, 21),
            new TimeOnly(9, 30, 0));
}
