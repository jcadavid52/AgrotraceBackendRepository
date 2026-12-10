using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Exceptions;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class ApplicationFertilizerTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid ProductId = Guid.Parse("4f8a2d10-1b3c-4d5e-9f60-1a2b3c4d5e6f");
    private static readonly DateOnly DateApplyAt = new(2026, 12, 10);
    private static readonly TimeOnly TimeApplyAt = new(15, 44, 40);

    [Theory]
    [InlineData(TypeFertilizer.Foliar, 5)]
    [InlineData(TypeFertilizer.Edaphic, 10)]
    [InlineData(TypeFertilizer.Organic, 20)]
    [InlineData(TypeFertilizer.Biological, 4)]
    [InlineData(TypeFertilizer.Fertigation, 7)]
    public void Create_CalculatesGracePeriodByType(TypeFertilizer type, int expectedDays)
    {
        var application = ApplicationFertilizer.Create(
            Guid.NewGuid(),
            3.5m,
            DateApplyAt,
            TimeApplyAt,
            "  Observación  ",
            PlotId,
            ProductId,
            type);

        var expectedStart = ToLocal(DateApplyAt, TimeApplyAt);
        application.Dose.ShouldBe(3.5m);
        application.PlotId.ShouldBe(PlotId);
        application.FertilizerProductId.ShouldBe(ProductId);
        application.Observation.ShouldBe("Observación");
        application.DaysGracePeriod.ShouldBe(expectedDays);
        application.DateTimeStartApplyAt.ShouldBe(expectedStart);
        application.DateTimeFinishGracePeriod.ShouldBe(ToLocal(DateApplyAt, TimeApplyAt).AddDays(expectedDays));
    }

    [Fact]
    public void Create_WithNullObservation_AllowsNull()
    {
        var application = ApplicationFertilizer.Create(
            Guid.NewGuid(),
            1m,
            DateApplyAt,
            TimeApplyAt,
            null,
            PlotId,
            ProductId,
            TypeFertilizer.Foliar);

        application.Observation.ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithNonPositiveDose_ThrowsBusinessRuleException(decimal dose)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), dose, DateApplyAt, TimeApplyAt, null, PlotId, ProductId, TypeFertilizer.Foliar));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_DOSE_INVALID");
    }

    [Fact]
    public void Create_WithDefaultDate_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), 1m, default, TimeApplyAt, null, PlotId, ProductId, TypeFertilizer.Foliar));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_DATE_REQUIRED");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankObservation_ThrowsBusinessRuleException(string observation)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), 1m, DateApplyAt, TimeApplyAt, observation, PlotId, ProductId, TypeFertilizer.Foliar));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_OBSERVATION_INVALID");
    }

    [Fact]
    public void Create_WithEmptyPlotId_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), 1m, DateApplyAt, TimeApplyAt, null, Guid.Empty, ProductId, TypeFertilizer.Foliar));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_PLOT_ID_REQUIRED");
    }

    [Fact]
    public void Create_WithEmptyFertilizerProductId_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), 1m, DateApplyAt, TimeApplyAt, null, PlotId, Guid.Empty, TypeFertilizer.Foliar));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_FERTILIZER_PRODUCT_ID_REQUIRED");
    }

    [Fact]
    public void Create_WithInvalidType_ThrowsBusinessRuleException()
    {
        var invalidType = (TypeFertilizer)999;

        var exception = Should.Throw<BusinessRuleException>(() =>
            ApplicationFertilizer.Create(Guid.NewGuid(), 1m, DateApplyAt, TimeApplyAt, null, PlotId, ProductId, invalidType));

        exception.Code.ShouldBe("APPLICATION_FERTILIZER_TYPE_INVALID");
    }

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
