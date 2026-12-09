namespace AgroTrace.Application.Features.Farms.CreateFarm;

public sealed record FarmLocationDto(
    double Latitude,
    double Longitude,
    double? Altitude,
    string Description);
