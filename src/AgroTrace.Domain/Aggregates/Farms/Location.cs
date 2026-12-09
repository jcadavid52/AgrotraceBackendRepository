using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Farms
{
    public sealed class Location : ValueObject
    {
        public double Latitude { get; }
        public double Longitude { get; }
        public double? Altitude { get; }
        public string Description { get; }

        private Location(
            double latitude,
            double longitude,
            string description,
            double? altitude = null)
        {
            Latitude = latitude;
            Longitude = longitude;
            Altitude = altitude;
            Description = description;
        }

        public static Location Create(double latitude, double longitude, string description, double? altitude = null)
        {
            if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude is < -90 or > 90)
                throw new BusinessRuleException("LATITUDE_FAILED", "La latitud debe estar entre -90 y 90 grados.");

            if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude is < -180 or > 180)
                throw new BusinessRuleException("LONGITUDE_FAILED", "La longitud debe estar entre -180 y 180 grados.");

            if (string.IsNullOrWhiteSpace(description))
                throw new BusinessRuleException("DESCRIPTION_FAILED", "La descripción es obligatoria.");

            return new Location(latitude, longitude, description, altitude);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Latitude;
            yield return Longitude;
            yield return Altitude;
            yield return Description;
        }
    }
}
