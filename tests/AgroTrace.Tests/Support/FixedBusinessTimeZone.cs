using AgroTrace.Domain.Common;

namespace AgroTrace.Tests.Support;

public sealed class FixedBusinessTimeZone : IBusinessTimeZone
{
    private readonly TimeZoneInfo _timeZone;

    public FixedBusinessTimeZone(string timeZoneId = "America/Bogota")
    {
        _timeZone = Resolve(timeZoneId);
    }

    public DateTimeOffset ToDateTimeOffset(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, _timeZone.GetUtcOffset(dateTime));
    }

    private static TimeZoneInfo Resolve(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
        }
        catch (InvalidTimeZoneException)
        {
        }

        if (TimeZoneInfo.TryConvertIanaIdToWindowsId(timeZoneId, out var windowsId))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
        }

        if (TimeZoneInfo.TryConvertWindowsIdToIanaId(timeZoneId, out var ianaId))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(ianaId);
        }

        throw new TimeZoneNotFoundException($"No se encontró la zona horaria '{timeZoneId}'.");
    }
}
