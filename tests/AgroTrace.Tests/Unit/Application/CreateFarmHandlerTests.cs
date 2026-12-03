using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateFarmHandlerTests
{
    private readonly IFarmRepository _repository = Substitute.For<IFarmRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private CreateFarmHandler CreateHandler() => new(_repository, _clock, _correlation);

    [Fact]
    public async Task Handle_NewNameAndCode_AddsFarmAndReturnsResult()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _repository.ExistsWithNameAndCodeAsync("Granja El Roble", "GR-001", Arg.Any<CancellationToken>()).Returns(false);

        var result = await CreateHandler().Handle(
            new CreateFarmCommandBuilder().WithName("  Granja El Roble ").WithCode(" GR-001 ").Build(),
            CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.Name.ShouldBe("Granja El Roble");
        result.Code.ShouldBe("GR-001");
        result.Location.Latitude.ShouldBe(4.6);
        result.Location.Longitude.ShouldBe(-74.1);
        result.Location.Altitude.ShouldBe(2600d);
        result.Location.Description.ShouldBe("Vereda Chapinero");

        await _repository.Received(1).AddAsync(
            Arg.Is<Farm>(farm => farm.Id == result.Id && farm.Name == "Granja El Roble" && farm.Code == "GR-001"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicatedNameAndCode_ThrowsConflictAndDoesNotAdd()
    {
        _repository.ExistsWithNameAndCodeAsync("Granja El Roble", "GR-001", Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(() =>
            CreateHandler().Handle(new CreateFarmCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("FARM_NAME_CODE_DUPLICATED");
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_SameNameWithDifferentCode_ChecksPairAndAddsFarm()
    {
        _repository.ExistsWithNameAndCodeAsync("Granja El Roble", "GR-002", Arg.Any<CancellationToken>()).Returns(false);

        await CreateHandler().Handle(
            new CreateFarmCommandBuilder().WithCode("GR-002").Build(),
            CancellationToken.None);

        await _repository.Received(1).ExistsWithNameAndCodeAsync("Granja El Roble", "GR-002", Arg.Any<CancellationToken>());
        await _repository.Received(1).AddAsync(Arg.Any<Farm>(), Arg.Any<CancellationToken>());
    }
}
