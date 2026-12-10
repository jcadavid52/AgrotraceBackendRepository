using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.ApplicationsFertilizers;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class ApplicationFertilizersApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    public ApplicationFertilizersApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201WithCreatedApplication()
    {
        var plotId = await CreatePlotAsync();
        var productId = await _factory.SeedFertilizerProductAsync(TypeFertilizer.Foliar);
        var request = NewRequest(productId);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateApplicationFertilizerResult>();
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.Dose.ShouldBe(request.Dose);
        created.DaysGracePeriod.ShouldBe(5);
        created.DateTimeStartApplyAt.ShouldBe(ToLocal(request.DateApplyAt, request.TimeApplyAt));
        created.DateTimeFinishGracePeriod.ShouldBe(ToLocal(request.DateApplyAt, request.TimeApplyAt).AddDays(5));
    }

    [Fact]
    public async Task Post_UnknownPlot_Returns404WithCode()
    {
        var productId = await _factory.SeedFertilizerProductAsync();
        var request = NewRequest(productId);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{Guid.NewGuid()}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("code").GetString().ShouldBe("PLOT_NOT_FOUND");
    }

    [Fact]
    public async Task Post_UnknownFertilizerProduct_Returns404WithCode()
    {
        var plotId = await CreatePlotAsync();
        var request = NewRequest(Guid.NewGuid());

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("code").GetString().ShouldBe("FERTILIZER_PRODUCT_NOT_FOUND");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_NonPositiveDose_Returns400(double dose)
    {
        var plotId = await CreatePlotAsync();
        var productId = await _factory.SeedFertilizerProductAsync();
        var request = new CreateApplicationFertilizerRequest(
            productId,
            (decimal)dose,
            new DateOnly(2026, 12, 10),
            new TimeOnly(15, 44, 40),
            "Observación");

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_BlankObservation_Returns400()
    {
        var plotId = await CreatePlotAsync();
        var productId = await _factory.SeedFertilizerProductAsync();
        var request = new CreateApplicationFertilizerRequest(
            productId,
            3.5m,
            new DateOnly(2026, 12, 10),
            new TimeOnly(15, 44, 40),
            "   ");

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private async Task<Guid> CreatePlotAsync()
    {
        var farmId = await CreateFarmAsync();
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest($"PARCELA-{Guid.NewGuid():N}", cropVarietyId, 2.5m);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var plot = await response.Content.ReadFromJsonAsync<CreatePlotResult>();
        plot.ShouldNotBeNull();
        return plot.Id;
    }

    private async Task<Guid> CreateFarmAsync()
    {
        var request = new CreateFarmRequest(
            $"Granja {Guid.NewGuid():N}",
            $"GR-{Guid.NewGuid():N}",
            new CreateFarmLocationRequest(4.6, -74.1, 2600, "Vereda Chapinero"));

        var response = await _client.PostAsJsonAsync("/api/v1/farms", request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var farm = await response.Content.ReadFromJsonAsync<CreateFarmResult>();
        farm.ShouldNotBeNull();
        return farm.Id;
    }

    private static CreateApplicationFertilizerRequest NewRequest(Guid fertilizerProductId) =>
        new(
            fertilizerProductId,
            3.5m,
            new DateOnly(2026, 12, 10),
            new TimeOnly(15, 44, 40),
            "Aplicar en la tarde");

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
