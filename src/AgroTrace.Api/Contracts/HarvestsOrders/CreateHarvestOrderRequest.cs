using AgroTrace.Domain.Aggregates.HarvestsOrders;

namespace AgroTrace.Api.Contracts.HarvestsOrders;

public sealed record CreateHarvestOrderRequest(
    DateOnly DateStart,
    TimeOnly TimeStart,
    decimal EstimatedGoalKilograms,
    string? Observations,
    CutType CutType,
    Guid GangId);
