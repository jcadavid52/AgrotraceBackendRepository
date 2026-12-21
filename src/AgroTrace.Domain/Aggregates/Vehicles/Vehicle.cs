using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Vehicles
{
    public sealed class Vehicle : AuditableAggregateRoot<int>
    {
        private Vehicle() { }

        private Vehicle(string sensorId, string licensePlate, string name)
        {
            if (string.IsNullOrWhiteSpace(sensorId))
            {
                throw new BusinessRuleException("VEHICLE_SENSOR_ID_REQUIRED", "El identificador del sensor del vehículo es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                throw new BusinessRuleException("VEHICLE_LICENSE_PLATE_REQUIRED", "La placa del vehículo es obligatoria.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("VEHICLE_NAME_REQUIRED", "El nombre del vehículo es obligatorio.");
            }

            SensorId = sensorId.Trim();
            LicensePlate = licensePlate.Trim();
            Name = name.Trim();
        }

        public static Vehicle Create(string sensorId, string licensePlate, string name)
            => new(sensorId, licensePlate, name);

        public string SensorId { get; private set; } = string.Empty;
        public string LicensePlate { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
    }
}
