namespace AgroTrace.Api.Contracts.Plots
{
    public sealed record CreatePlotRequest(
        string Code,
        Guid CropVarietyId,
        decimal Hectares);
}
