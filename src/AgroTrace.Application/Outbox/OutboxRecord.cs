namespace AgroTrace.Application.Outbox;

/// <summary>Vista de un mensaje de outbox que Application puede leer sin conocer EF Core.</summary>
public sealed record OutboxRecord(Guid Id, string EventType, string Payload, int RetryCount);
