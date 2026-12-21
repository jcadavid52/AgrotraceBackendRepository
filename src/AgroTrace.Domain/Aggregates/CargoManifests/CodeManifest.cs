using System.Security.Cryptography;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.CargoManifests
{
    public sealed class CodeManifest : ValueObject
    {
        private const string Prefix = "MAN";
        private const string TimestampFormat = "yyyyMMddHHmmss";
        private const int RandomSuffixLength = 6;

        private CodeManifest(
            DateTimeOffset scheduledDeparture,
            string value)
        {
            if (scheduledDeparture == default)
            {
                throw new BusinessRuleException(
                    "DATETIME_SCHEDULEDDEPARTURE_REQUIRED",
                    "La fecha y hora de salida programada es obligatoria");
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new BusinessRuleException(
                    "CODE_MANIFEST_REQUIRED",
                    "El código de manifiesto es obligatorio");
            }

            ScheduledDeparture = scheduledDeparture;
            Value = value;
        }

        public static CodeManifest Create(
            IBusinessTimeZone businessTimeZone,
            DateOnly dateScheduledDeparture,
            TimeOnly timeScheduledDeparture)
        {
            ArgumentNullException.ThrowIfNull(businessTimeZone);

            if (dateScheduledDeparture == default)
            {
                throw new BusinessRuleException(
                    "DATE_SCHEDULEDDEPARTURE_REQUIRED",
                    "La fecha de salida programada es obligatoria");
            }

            if (timeScheduledDeparture == default)
            {
                throw new BusinessRuleException(
                    "TIME_SCHEDULEDDEPARTURE_REQUIRED",
                    "La hora de salida programada es obligatoria");
            }

            var dateTimeScheduledDeparture = businessTimeZone.ToDateTimeOffset(
                dateScheduledDeparture,
                timeScheduledDeparture);

            var code = GenerateCode(dateTimeScheduledDeparture);

            return new CodeManifest(dateTimeScheduledDeparture, code);
        }

        public static CodeManifest FromExisting(DateTimeOffset scheduledDeparture, string value)
            => new(scheduledDeparture, value);

        private static string GenerateCode(DateTimeOffset currentDateTime)
        {
            var timestamp = currentDateTime.ToString(TimestampFormat);
            var suffix = GenerateRandomCode(RandomSuffixLength);
            return $"{Prefix}-{timestamp}-{suffix}";
        }

        private static string GenerateRandomCode(int length)
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            return RandomNumberGenerator.GetString(alphabet, length);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
            yield return ScheduledDeparture;
        }

        public DateTimeOffset ScheduledDeparture { get; }
        public string Value { get; }

        public override string ToString() => Value;

        public static implicit operator string(CodeManifest codeManifest) => codeManifest.Value;
    }
}
