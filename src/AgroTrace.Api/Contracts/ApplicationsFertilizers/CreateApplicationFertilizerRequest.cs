namespace AgroTrace.Api.Contracts.ApplicationsFertilizers;

public sealed record CreateApplicationFertilizerRequest(
    Guid FertilizerProductId,
    decimal Dose,
    DateOnly DateApplyAt,
    TimeOnly TimeApplyAt,
    string? Observation);
