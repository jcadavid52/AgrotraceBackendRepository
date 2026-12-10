using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;

namespace AgroTrace.Tests.Builders;

public sealed class CreateApplicationFertilizerCommandBuilder
{
    private Guid _fertilizerProductId = Guid.Parse("4f8a2d10-1b3c-4d5e-9f60-1a2b3c4d5e6f");
    private decimal _dose = 3.5m;
    private DateOnly _dateApplyAt = new(2026, 12, 10);
    private TimeOnly _timeApplyAt = new(15, 44, 40);
    private string? _observation = "Aplicar en la tarde";
    private Guid _plotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");

    public CreateApplicationFertilizerCommandBuilder WithFertilizerProductId(Guid fertilizerProductId)
    {
        _fertilizerProductId = fertilizerProductId;
        return this;
    }

    public CreateApplicationFertilizerCommandBuilder WithDose(decimal dose)
    {
        _dose = dose;
        return this;
    }

    public CreateApplicationFertilizerCommandBuilder WithDateApplyAt(DateOnly dateApplyAt)
    {
        _dateApplyAt = dateApplyAt;
        return this;
    }

    public CreateApplicationFertilizerCommandBuilder WithTimeApplyAt(TimeOnly timeApplyAt)
    {
        _timeApplyAt = timeApplyAt;
        return this;
    }

    public CreateApplicationFertilizerCommandBuilder WithObservation(string? observation)
    {
        _observation = observation;
        return this;
    }

    public CreateApplicationFertilizerCommandBuilder WithPlotId(Guid plotId)
    {
        _plotId = plotId;
        return this;
    }

    public CreateApplicationFertilizerCommand Build() => new()
    {
        FertilizerProductId = _fertilizerProductId,
        Dose = _dose,
        DateApplyAt = _dateApplyAt,
        TimeApplyAt = _timeApplyAt,
        Observation = _observation,
        PlotId = _plotId
    };
}
