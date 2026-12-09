using AgroTrace.Application.Features.Plots.CreatePlot;

namespace AgroTrace.Tests.Builders;

public sealed class CreatePlotCommandBuilder
{
    private string _code = "PARCELA-001";
    private Guid _cropVarietyId = Guid.Parse("8f6f9c1e-6f4a-4f5a-9b3e-2a1d0c9b8a71");
    private Guid _farmId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private decimal _hectares = 2.5m;

    public CreatePlotCommandBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public CreatePlotCommandBuilder WithCropVarietyId(Guid cropVarietyId)
    {
        _cropVarietyId = cropVarietyId;
        return this;
    }

    public CreatePlotCommandBuilder WithFarmId(Guid farmId)
    {
        _farmId = farmId;
        return this;
    }

    public CreatePlotCommandBuilder WithHectares(decimal hectares)
    {
        _hectares = hectares;
        return this;
    }

    public CreatePlotCommand Build() => new()
    {
        Code = _code,
        CropVarietyId = _cropVarietyId,
        FarmId = _farmId,
        Hectares = _hectares
    };
}
