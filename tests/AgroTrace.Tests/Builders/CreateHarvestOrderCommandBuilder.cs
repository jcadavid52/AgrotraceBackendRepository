using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Domain.Aggregates.HarvestsOrders;

namespace AgroTrace.Tests.Builders;

public sealed class CreateHarvestOrderCommandBuilder
{
    private Guid _plotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private Guid _gangId = Guid.Parse("7b1d2e34-9c8a-4f5b-8d6e-2a1b3c4d5e6f");
    private DateOnly _dateStart = new(2026, 12, 20);
    private TimeOnly _timeStart = new(8, 30, 0);
    private decimal _estimatedGoalKilograms = 1500m;
    private string? _observations = "Cosecha programada";
    private CutType _cutType = CutType.FIRST_EXPORT;

    public CreateHarvestOrderCommandBuilder WithPlotId(Guid plotId)
    {
        _plotId = plotId;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithGangId(Guid gangId)
    {
        _gangId = gangId;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithDateStart(DateOnly dateStart)
    {
        _dateStart = dateStart;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithTimeStart(TimeOnly timeStart)
    {
        _timeStart = timeStart;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithEstimatedGoalKilograms(decimal estimatedGoalKilograms)
    {
        _estimatedGoalKilograms = estimatedGoalKilograms;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithObservations(string? observations)
    {
        _observations = observations;
        return this;
    }

    public CreateHarvestOrderCommandBuilder WithCutType(CutType cutType)
    {
        _cutType = cutType;
        return this;
    }

    public CreateHarvestOrderCommand Build() => new()
    {
        PlotId = _plotId,
        GangId = _gangId,
        DateStart = _dateStart,
        TimeStart = _timeStart,
        EstimatedGoalKilograms = _estimatedGoalKilograms,
        Observations = _observations,
        CutType = _cutType
    };
}
