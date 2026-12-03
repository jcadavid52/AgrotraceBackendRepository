namespace AgroTrace.Infrastructure.Persistence;

public enum DatabaseProvider
{
    InMemory,
    SqlServer
}

public sealed class PersistenceOptions
{
    public const string SectionName = "PersistenceOptions";

    public DatabaseProvider Provider { get; set; }

    public string ConnectionString { get; set; } = string.Empty;

    public string DatabaseMemoryName { get; set; } = string.Empty;

    public bool AutomaticMigrations { get; set; }

    public bool AutomaticSeedData { get; set; }

    public int OutboxPollingIntervalSeconds { get; set; } = 5;
}
