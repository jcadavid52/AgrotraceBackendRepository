namespace AgroTrace.Api.Contracts.HarvestsOrders;

public sealed record RegisterHarvestCollectionRequest(
    Guid OperatorId,
    int QuantityCrates,
    decimal WeightKilograms,
    DateOnly DateCollection,
    TimeOnly TimeCollection);
