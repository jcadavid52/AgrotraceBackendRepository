namespace AgroTrace.Domain.Common;

public interface IBusinessTimeZone
{
    DateTimeOffset ToDateTimeOffset(DateOnly date, TimeOnly time);
}
