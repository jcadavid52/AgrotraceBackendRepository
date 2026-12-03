using AgroTrace.Application.Features.Samples.GetSampleItem;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using AgroTrace.Tests.Builders;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class GetSampleItemHandlerTests
{
    private readonly IReadRepository<SampleItem, Guid> _repository = Substitute.For<IReadRepository<SampleItem, Guid>>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();

    private GetSampleItemHandler CreateHandler() => new(_repository, _cache);

    [Fact]
    public async Task CacheHit_ReturnsCachedValueWithoutQueryingRepository()
    {
        var id = Guid.NewGuid();
        var cached = new GetSampleItemResult(id, "En caché", DateTimeOffset.UtcNow);
        _cache.GetAsync<GetSampleItemResult>($"sample:{id}", Arg.Any<CancellationToken>()).Returns(cached);

        var result = await CreateHandler().Handle(new GetSampleItemQuery { Id = id }, CancellationToken.None);

        result.ShouldBe(cached);
        await _repository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
    }

    [Fact]
    public async Task CacheMiss_LoadsItemAndStoresItInCache()
    {
        var item = new SampleItemBuilder().WithName("Desde BD").Build();
        _cache.GetAsync<GetSampleItemResult>($"sample:{item.Id}", Arg.Any<CancellationToken>()).Returns((GetSampleItemResult?)null);
        _repository.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);

        var result = await CreateHandler().Handle(new GetSampleItemQuery { Id = item.Id }, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Name.ShouldBe("Desde BD");
        await _cache.Received(1).SetAsync<GetSampleItemResult>(
            $"sample:{item.Id}",
            Arg.Is<GetSampleItemResult>(value => value.Id == item.Id),
            TimeSpan.FromMinutes(5),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UnknownId_ReturnsNullAndDoesNotCache()
    {
        var id = Guid.NewGuid();
        _cache.GetAsync<GetSampleItemResult>($"sample:{id}", Arg.Any<CancellationToken>()).Returns((GetSampleItemResult?)null);
        _repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((SampleItem?)null);

        var result = await CreateHandler().Handle(new GetSampleItemQuery { Id = id }, CancellationToken.None);

        result.ShouldBeNull();
        await _cache.DidNotReceiveWithAnyArgs().SetAsync<GetSampleItemResult>(default!, default!, default, default);
    }
}
