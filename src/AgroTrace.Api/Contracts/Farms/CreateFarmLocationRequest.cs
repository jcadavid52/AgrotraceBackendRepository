namespace AgroTrace.Api.Contracts.Farms;

public sealed record CreateFarmLocationRequest(
    double Latitude,
    double Longitude,
    double? Altitude,
    string Description);
