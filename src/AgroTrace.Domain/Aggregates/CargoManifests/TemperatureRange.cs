using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.CargoManifests
{
    public sealed class TemperatureRange : ValueObject
    {
        private const decimal MinAllowedCelsius = 0m;
        private const decimal MaxAllowedCelsius = 9m;

        public decimal MinCelsius { get; }
        public decimal MaxCelsius { get; }

        private TemperatureRange(decimal minCelsius, decimal maxCelsius)
        {
            MinCelsius = minCelsius;
            MaxCelsius = maxCelsius;
        }

        public static TemperatureRange Create(decimal minCelsius, decimal maxCelsius)
        {
            if (minCelsius >= maxCelsius)
            {
                throw new BusinessRuleException(
                    "CARGO_MANIFEST_TEMPERATURE_RANGE_INVALID",
                    "La temperatura mínima debe ser menor que la temperatura máxima.");
            }

            if (minCelsius < MinAllowedCelsius || maxCelsius > MaxAllowedCelsius)
            {
                throw new BusinessRuleException(
                    "CARGO_MANIFEST_TEMPERATURE_RANGE_OUT_OF_BOUNDS",
                    $"El rango de temperatura debe estar entre {MinAllowedCelsius}°C y {MaxAllowedCelsius}°C.");
            }

            return new TemperatureRange(minCelsius, maxCelsius);
        }

        public bool IsOutside(decimal temperatureCelsius) =>
            temperatureCelsius < MinCelsius || temperatureCelsius > MaxCelsius;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return MinCelsius;
            yield return MaxCelsius;
        }
    }
}
