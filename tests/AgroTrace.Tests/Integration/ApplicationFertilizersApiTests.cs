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
using AgroTrace.Domain.Common;
using AgroTrace.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class ApplicationFertilizersApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;
    private readonly IBusinessTimeZone _businessTimeZone;

    public ApplicationFertilizersApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _businessTimeZone = factory.Services.GetRequiredService<IBusinessTimeZone>();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201WithCreatedApplication()
    {
        var plotId = await CreatePlotAsync();
        var productId = await _factory.SeedFertilizerProductAsync(TypeFertilizer.Foliar);
        var request = NewRequest(productId);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateApplicationFertilizerResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.Dose.ShouldBe(request.Dose);
        created.DaysGracePeriod.ShouldBe(5);
        created.DateTimeStartApplyAt.ShouldBe(_businessTimeZone.ToDateTimeOffset(request.DateApplyAt, request.TimeApplyAt));
        created.DateTimeFinishGracePeriod.ShouldBe(_businessTimeZone.ToDateTimeOffset(request.DateApplyAt.AddDays(5), request.TimeApplyAt));
    }

    [Fact]
    public async Task Post_UnknownPlot_Returns404WithCode()
    {
        var productId = await _factory.SeedFertilizerProductAsync();
        var request = NewRequest(productId);

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{Guid.NewGuid()}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("PLOT_NOT_FOUND");
    }

    [Fact]
    public async Task Post_UnknownFertilizerProduct_Returns404WithCode()
    {
        var plotId = await CreatePlotAsync();
        var request = NewRequest(Guid.NewGuid());

        var response = await _client.PostAsJsonAsync($"/api/v1/plots/{plotId}/applications-fertilizers", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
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
            "ObservaciÃ³n");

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

        var plot = await response.Content.ReadFromJsonAsync<CreatePlotResult>(TestJson.Options);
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

        var farm = await response.Content.ReadFromJsonAsync<CreateFarmResult>(TestJson.Options);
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
}

