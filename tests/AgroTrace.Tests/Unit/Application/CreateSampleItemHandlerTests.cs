using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.Samples.CreateSampleItem;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateSampleItemHandlerTests
{
    private readonly ISampleRepository _repository = Substitute.For<ISampleRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private CreateSampleItemHandler CreateHandler() => new(_repository, _clock, _correlation);

    [Fact]
    public async Task Handle_NewName_AddsItemAndReturnsResult()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _repository.ExistsWithNameAsync("Lote norte", Arg.Any<CancellationToken>()).Returns(false);

        var result = await CreateHandler().Handle(
            new CreateSampleItemCommandBuilder().WithName("  Lote norte ").Build(),
            CancellationToken.None);

        result.Name.ShouldBe("Lote norte");
        result.Id.ShouldNotBe(Guid.Empty);

        await _repository.Received(1).AddAsync(
            Arg.Is<SampleItem>(item => item.Name == "Lote norte" && item.Id == result.Id),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicatedName_ThrowsConflictAndDoesNotAdd()
    {
        _repository.ExistsWithNameAsync("Repetido", Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(() =>
            CreateHandler().Handle(
                new CreateSampleItemCommandBuilder().WithName("Repetido").Build(),
                CancellationToken.None));

        exception.Code.ShouldBe("SAMPLE_NAME_DUPLICATED");
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }
}
