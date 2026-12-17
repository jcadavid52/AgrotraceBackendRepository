using AgroTrace.Domain.Common;

namespace AgroTrace.Infrastructure.Clock;

public sealed class BusinessTimeZone : IBusinessTimeZone
{
    private readonly TimeZoneInfo _timeZone;

    public BusinessTimeZone(BusinessTimeOptions options)
    {
        _timeZone = Resolve(options.TimeZoneId);
    }

    public DateTimeOffset ToDateTimeOffset(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, _timeZone.GetUtcOffset(dateTime));
    }

    private static TimeZoneInfo Resolve(string? timeZoneId)
    {
        var id = string.IsNullOrWhiteSpace(timeZoneId) ? "America/Bogota" : timeZoneId.Trim();

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException)
        {
        }
        catch (InvalidTimeZoneException)
        {
        }

        if (TimeZoneInfo.TryConvertIanaIdToWindowsId(id, out var windowsId))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
        }

        if (TimeZoneInfo.TryConvertWindowsIdToIanaId(id, out var ianaId))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(ianaId);
        }

        throw new TimeZoneNotFoundException($"No se encontró la zona horaria configurada '{id}'.");
    }
}
