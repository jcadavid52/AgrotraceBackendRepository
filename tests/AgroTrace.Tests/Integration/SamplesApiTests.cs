using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgroTrace.Api.Contracts.Samples;
using AgroTrace.Application.Features.Samples.CreateSampleItem;
using AgroTrace.Application.Features.Samples.GetSampleItem;
using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AgroTrace.Tests.Integration;

public sealed class SamplesApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    public SamplesApiTests(ApiTestFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidName_Returns201AndCanBeReadBack()
    {
        var name = UniqueName();

        var response = await _client.PostAsJsonAsync("/api/v1/samples", new CreateSampleItemRequestBuilder().WithName(name).Build());

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateSampleItemResult>();
        created.ShouldNotBeNull();
        created.Name.ShouldBe(name);

        var getResponse = await _client.GetAsync($"/api/v1/samples/{created.Id}");

        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var fetched = await getResponse.Content.ReadFromJsonAsync<GetSampleItemResult>();
        fetched.ShouldNotBeNull();
        fetched.Id.ShouldBe(created.Id);
        fetched.Name.ShouldBe(name);
    }

    [Fact]
    public async Task Post_CreatesOutboxMessageInSameUnitOfWork()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var before = context.OutboxMessages.Count();

        var response = await _client.PostAsJsonAsync("/api/v1/samples", new CreateSampleItemRequestBuilder().WithName(UniqueName()).Build());

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        context.ChangeTracker.Clear();
        context.OutboxMessages.Count().ShouldBeGreaterThan(before);
    }

    [Fact]
    public async Task Post_DuplicatedName_Returns409WithCode()
    {
        var name = UniqueName();
        var request = new CreateSampleItemRequestBuilder().WithName(name).Build();
        (await _client.PostAsJsonAsync("/api/v1/samples", request)).StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await _client.PostAsJsonAsync("/api/v1/samples", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("code").GetString().ShouldBe("SAMPLE_NAME_DUPLICATED");
    }

    [Fact]
    public async Task Post_BlankName_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/samples", new CreateSampleItemRequestBuilder().WithName(" ").Build());

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var response = await _client.GetAsync($"/api/v1/samples/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Health_Live_Returns200()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Health_Ready_Returns200()
    {
        var response = await _client.GetAsync("/ready");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static string UniqueName() => $"Elemento {Guid.NewGuid():N}";
}
