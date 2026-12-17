using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.Farms;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class FarmsApiTests : IClassFixture<ApiTestFactory>
{
    private readonly HttpClient _client;

    public FarmsApiTests(ApiTestFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidRequest_Returns201WithLocation()
    {
        var request = NewRequest(UniqueName(), UniqueCode());

        var response = await _client.PostAsJsonAsync("/api/v1/farms", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateFarmResult>(TestJson.Options);
        created.ShouldNotBeNull();
        created.Id.ShouldNotBe(Guid.Empty);
        created.Name.ShouldBe(request.Name);
        created.Code.ShouldBe(request.Code);
        created.Location.Latitude.ShouldBe(4.6);
        created.Location.Longitude.ShouldBe(-74.1);
        created.Location.Altitude.ShouldBe(2600d);
        created.Location.Description.ShouldBe("Vereda Chapinero");
    }

    [Fact]
    public async Task Post_SameNameWithDifferentCode_Returns201()
    {
        var name = UniqueName();
        (await _client.PostAsJsonAsync("/api/v1/farms", NewRequest(name, UniqueCode())))
            .StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await _client.PostAsJsonAsync("/api/v1/farms", NewRequest(name, UniqueCode()));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Post_DuplicatedNameAndCode_Returns409WithCode()
    {
        var request = NewRequest(UniqueName(), UniqueCode());
        (await _client.PostAsJsonAsync("/api/v1/farms", request)).StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await _client.PostAsJsonAsync("/api/v1/farms", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        problem.GetProperty("code").GetString().ShouldBe("FARM_NAME_CODE_DUPLICATED");
    }

    [Fact]
    public async Task Post_WithoutLocation_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/farms", new { name = UniqueName(), code = UniqueCode() });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_LatitudeOutOfRange_Returns400()
    {
        var request = new CreateFarmRequest(
            UniqueName(),
            UniqueCode(),
            new CreateFarmLocationRequest(91, -74.1, null, "Vereda Chapinero"));

        var response = await _client.PostAsJsonAsync("/api/v1/farms", request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private static CreateFarmRequest NewRequest(string name, string code) =>
        new(name, code, new CreateFarmLocationRequest(4.6, -74.1, 2600, "Vereda Chapinero"));

    private static string UniqueName() => $"Granja {Guid.NewGuid():N}";

    private static string UniqueCode() => $"GR-{Guid.NewGuid():N}";
}

