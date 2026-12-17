using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.ApplicationsFertilizers;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.HarvestsOrders;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using AgroTrace.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class HarvestOrdersApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    public HarvestOrdersApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201AndPersistsHarvestOrder()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedGangAsync(farmId);
        var request = NewRequest(gangId, new DateOnly(2026, 12, 20));

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateHarvestOrderResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.DateTimeStart.ShouldBe(ToLocal(request.DateStart, request.TimeStart));
        created.EstimatedGoalKilograms.ShouldBe(request.EstimatedGoalKilograms);
        created.Observations.ShouldBe(request.Observations);
        created.CutType.ShouldBe(request.CutType);
        created.PlotId.ShouldBe(plotId);
        created.GangId.ShouldBe(gangId);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AgroTraceDbContext>();
        (await context.HarvestOrders.AnyAsync(order => order.Id == created.Id)).ShouldBeTrue();
    }

    [Fact]
    public async Task Post_UnknownPlot_Returns404WithCode()
    {
        var farmId = await CreateFarmAsync();
        var gangId = await _factory.SeedGangAsync(farmId);
        var request = NewRequest(gangId, new DateOnly(2026, 12, 20));

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{Guid.NewGuid()}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("PLOT_NOT_FOUND");
    }

    [Fact]
    public async Task Post_UnknownGang_Returns404WithCode()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var request = NewRequest(Guid.NewGuid(), new DateOnly(2026, 12, 20));

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("GANG_NOT_FOUND");
    }

    [Fact]
    public async Task Post_DateInsideGracePeriod_Returns422WithRestrictiveInputDetail()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedGangAsync(farmId);
        var productId = await _factory.SeedFertilizerProductAsync(TypeFertilizer.Foliar);
        var applicationId = await CreateApplicationFertilizerAsync(plotId, productId);
        var request = NewRequest(gangId, new DateOnly(2026, 12, 12));

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("RESTRICTIVE_INPUT_FOUND");

        var detail = problem.GetProperty("restrictiveInputDetail");
        detail.GetProperty("applicationFertilizerId").GetString().ShouldBe(applicationId.ToString());
        detail.GetProperty("fertilizerProductName").GetString().ShouldNotBeNullOrWhiteSpace();
        detail.GetProperty("typeFertilizer").GetString().ShouldBe(TypeFertilizer.Foliar.ToString());
        detail.GetProperty("daysGracePeriod").GetInt32().ShouldBe(5);
        detail.GetProperty("remainingDays").GetInt32().ShouldBe(3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_NonPositiveEstimatedGoal_Returns400(double estimatedGoalKilograms)
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedGangAsync(farmId);
        var request = NewRequest(
            gangId,
            new DateOnly(2026, 12, 20),
            estimatedGoalKilograms: (decimal)estimatedGoalKilograms);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_BlankObservations_Returns400()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedGangAsync(farmId);
        var request = NewRequest(gangId, new DateOnly(2026, 12, 20), observations: "   ");

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_DefaultDateStart_Returns400()
    {
        var farmId = await CreateFarmAsync();
        var plotId = await CreatePlotAsync(farmId);
        var gangId = await _factory.SeedGangAsync(farmId);
        var request = NewRequest(gangId, default);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/harvest-orders", request);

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

    private async Task<Guid> CreateApplicationFertilizerAsync(Guid plotId, Guid productId)
    {
        var request = new CreateApplicationFertilizerRequest(
            productId,
            3.5m,
            new DateOnly(2026, 12, 10),
            new TimeOnly(10, 0, 0),
            "AplicaciÃ³n inicial");

        var response = await _client.PostAsJsonAsync(
            $"/api/v1/plots/{plotId}/applications-fertilizers",
            request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<CreateApplicationFertilizerResult>(TestJson.Options);
        created.ShouldNotBeNull();
        return created.Id;
    }

    private static CreateHarvestOrderRequest NewRequest(
        Guid gangId,
        DateOnly dateStart,
        decimal estimatedGoalKilograms = 1500m,
        string? observations = "Cosecha programada") =>
        new(
            dateStart,
            new TimeOnly(8, 30, 0),
            estimatedGoalKilograms,
            observations,
            CutType.FIRST_EXPORT,
            gangId);

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}

