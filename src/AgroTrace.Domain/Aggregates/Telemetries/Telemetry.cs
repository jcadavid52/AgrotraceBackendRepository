using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Telemetries
{
    public sealed class Telemetry : AggregateRoot<Guid>
    {
        private Telemetry(){ }

        public Telemetry(
            decimal temperatureCelsius,
            decimal relativeHumidity,
            DateTimeOffset timeInfo,
            Guid cargoManifestId,
            string sensorId): base(Guid.NewGuid())
        {
            if (temperatureCelsius < -273.15m)
                throw new BusinessRuleException(
                    "TEMPERATURE_CELSIUS_INVALID",
                    "La temperatura no puede ser inferior al cero absoluto.");

            if (relativeHumidity < 0 || relativeHumidity > 100)
                throw new BusinessRuleException(
                    "RELATIVE_HUMIDITY_INVALID",
                    "La humedad relativa debe estar entre 0 y 100.");

            if (timeInfo == default)
                throw new BusinessRuleException(
                    "TIME_INFO_REQUIRED",
                    "La fecha y hora del registro de telemetría son obligatorias.");

            if (cargoManifestId == Guid.Empty)
                throw new BusinessRuleException(
                    "CARGO_MANIFEST_ID_REQUIRED",
                    "El manifiesto de carga es obligatorio.");

            if (string.IsNullOrWhiteSpace(sensorId))
                throw new BusinessRuleException(
                    "SENSOR_ID_REQUIRED",
                    "El identificador del sensor es obligatorio.");

            TemperatureCelsius = temperatureCelsius;
            RelativeHumidity = relativeHumidity;
            TimeInfo = timeInfo;
            CargoManifestId = cargoManifestId;
            SensorId = sensorId;
        }

        public decimal TemperatureCelsius { get; private set; }
        public decimal RelativeHumidity { get; private set; }
        public DateTimeOffset TimeInfo { get; private set; }
        public Guid CargoManifestId { get; private set; }
        public string SensorId { get; private set; } = string.Empty;
    }
}
