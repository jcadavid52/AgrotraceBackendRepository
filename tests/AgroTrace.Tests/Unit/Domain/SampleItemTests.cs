using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Samples.Events;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class SampleItemTests
{
    [Fact]
    public void Create_TrimsNameAndRaisesCreatedEvent()
    {
        var item = new SampleItemBuilder()
            .WithName("  Lote norte  ")
            .WithCorrelationId("corr-1")
            .Build();

        item.Name.ShouldBe("Lote norte");
        item.DomainEvents.ShouldHaveSingleItem();

        var created = item.DomainEvents.Single().ShouldBeOfType<SampleItemCreatedEvent>();
        created.AggregateId.ShouldBe(item.Id);
        created.Name.ShouldBe("Lote norte");
        created.CorrelationId.ShouldBe("corr-1");
    }

    [Fact]
    public void Create_UsesClockForEventTimestamp()
    {
        var now = new DateTimeOffset(2026, 6, 15, 10, 30, 0, TimeSpan.Zero);

        var item = new SampleItemBuilder().WithClock(new FixedClock(now)).Build();

        item.DomainEvents.Single().OccurredAt.ShouldBe(now);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsBusinessRuleException(string name)
    {
        var exception = Should.Throw<BusinessRuleException>(() => new SampleItemBuilder().WithName(name).Build());

        exception.Code.ShouldBe("SAMPLE_NAME_REQUIRED");
    }

    [Fact]
    public void Rename_TrimsNewName()
    {
        var item = new SampleItemBuilder().WithName("Original").Build();

        item.Rename("  Nuevo  ");

        item.Name.ShouldBe("Nuevo");
    }

    [Fact]
    public void Rename_WithBlankName_ThrowsAndKeepsPreviousName()
    {
        var item = new SampleItemBuilder().WithName("Original").Build();

        Should.Throw<BusinessRuleException>(() => item.Rename(" "));

        item.Name.ShouldBe("Original");
    }

    [Fact]
    public void SoftDelete_MarksItemAsDeletedAndRestoreClearsIt()
    {
        var item = new SampleItemBuilder().Build();
        var at = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero);

        item.SoftDelete(at, "usuario-1");

        item.IsDeleted.ShouldBeTrue();
        item.DeletedAt.ShouldBe(at);
        item.DeletedBy.ShouldBe("usuario-1");

        item.Restore();

        item.IsDeleted.ShouldBeFalse();
        item.DeletedAt.ShouldBeNull();
        item.DeletedBy.ShouldBeNull();
    }
}
