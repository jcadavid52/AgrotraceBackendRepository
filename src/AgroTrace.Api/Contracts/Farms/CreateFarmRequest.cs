namespace AgroTrace.Api.Contracts.Farms;

public sealed record CreateFarmRequest(
    string Name,
    string Code,
    CreateFarmLocationRequest Location);
