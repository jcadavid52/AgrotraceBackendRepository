using AgroTrace.Domain.Aggregates.CargoManifests.Entities;
using AgroTrace.Domain.Aggregates.CropsVarieties;

namespace AgroTrace.Domain.Aggregates.CargoManifests
{
    public static class ColdChainOptimalRangePolicy
    {
        public static readonly TimeSpan MaxOutOfRangeDuration = TimeSpan.FromMinutes(5);

        private static readonly TemperatureRange HassOptimalRange = TemperatureRange.Create(4m, 7m);
        private static readonly TemperatureRange GulupaOptimalRange = TemperatureRange.Create(2m, 8m);

        public static TemperatureRange? GetOptimalRangeForVariety(CropVarietyType varietyType) =>
            varietyType switch
            {
                CropVarietyType.Hass => HassOptimalRange,
                CropVarietyType.Gulupa => GulupaOptimalRange,
                _ => null
            };

        public static bool HasSustainedOutOfRangeBreach(
            IReadOnlyCollection<Telemetry> telemetries,
            IReadOnlyCollection<CropVarietyType> varietyTypes,
            DateTimeOffset currentTimeInfo)
        {
            var readingsUpToCurrent = telemetries
                .Where(telemetry => telemetry.TimeInfo <= currentTimeInfo)
                .OrderBy(telemetry => telemetry.TimeInfo)
                .ToList();

            foreach (var varietyType in varietyTypes.Distinct())
            {
                var optimalRange = GetOptimalRangeForVariety(varietyType);
                if (optimalRange is null)
                {
                    continue;
                }

                DateTimeOffset? streakStart = null;
                for (int i = readingsUpToCurrent.Count - 1; i >= 0; i--)
                {
                    if (!optimalRange.IsOutside(readingsUpToCurrent[i].TemperatureCelsius))
                    {
                        break;
                    }

                    streakStart = readingsUpToCurrent[i].TimeInfo;
                }

                if (streakStart.HasValue &&
                    currentTimeInfo - streakStart.Value > MaxOutOfRangeDuration)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
