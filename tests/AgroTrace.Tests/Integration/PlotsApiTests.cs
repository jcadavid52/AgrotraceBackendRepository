using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Api.Contracts.Plots;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class PlotsApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    public PlotsApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201WithCreatedPlot()
    {
        var farmId = await CreateFarmAsync();
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest(UniqueCode(), cropVarietyId, 2.5m);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreatePlotResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.Code.ShouldBe(request.Code);
        created.CropVarietyId.ShouldBe(cropVarietyId);
        created.Hectares.ShouldBe(2.5m);
        created.FarmId.ShouldBe(farmId);
        created.OperativeStatus.ShouldBe(OperativeStatus.Active);
    }

    [Fact]
    public async Task Post_DuplicatedCode_Returns409WithCode()
    {
        var farmId = await CreateFarmAsync();
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest(UniqueCode(), cropVarietyId, 1.5m);

        (await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request))
            .StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("PLOT_CODE_DUPLICATED");
    }

    [Fact]
    public async Task Post_UnknownFarm_Returns404WithCode()
    {
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest(UniqueCode(), cropVarietyId, 1m);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{Guid.NewGuid()}/plots", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("FARM_NOT_FOUND");
    }

    [Fact]
    public async Task Post_UnknownCropVariety_Returns404WithCode()
    {
        var farmId = await CreateFarmAsync();
        var request = new CreatePlotRequest(UniqueCode(), Guid.NewGuid(), 1m);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("CROP_VARIETY_NOT_FOUND");
    }

    [Fact]
    public async Task Post_EmptyCode_Returns400()
    {
        var farmId = await CreateFarmAsync();
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest("   ", cropVarietyId, 1m);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Post_NonPositiveHectares_Returns400(double hectares)
    {
        var farmId = await CreateFarmAsync();
        var cropVarietyId = await _factory.SeedCropVarietyAsync();
        var request = new CreatePlotRequest(UniqueCode(), cropVarietyId, (decimal)hectares);

        var response = await _client.PostAsJsonAsync($"/api/v1/farms/{farmId}/plots", request);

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

    private static string UniqueCode() => $"PARCELA-{Guid.NewGuid():N}";
}

