namespace AgroTrace.Application.Ports.Out;

/// <summary>
/// Publica eventos de integración mediante el outbox. La implementación vive en Infrastructure.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync(object @event, CancellationToken cancellationToken = default);
}
