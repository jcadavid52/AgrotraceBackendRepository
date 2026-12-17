namespace AgroTrace.Infrastructure.Clock;

public sealed class BusinessTimeOptions
{
    public const string SectionName = "BusinessTime";

    public string TimeZoneId { get; set; } = "America/Bogota";
}
