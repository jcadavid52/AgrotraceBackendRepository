using AgroTrace.Domain.Common;

namespace AgroTrace.Tests.Support;

public sealed class FixedClock : IClock
{
    public FixedClock(DateTimeOffset utcNow) => UtcNow = utcNow;

    public DateTimeOffset UtcNow { get; }
}
