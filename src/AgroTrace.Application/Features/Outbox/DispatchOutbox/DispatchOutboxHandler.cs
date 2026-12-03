using System.Text.Json;
using AgroTrace.Application.Messaging;
using AgroTrace.Application.Outbox;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Application.Features.Outbox.DispatchOutbox;

public sealed class DispatchOutboxHandler : IRequestHandler<DispatchOutboxCommand, int>
{
    private const int MaxRetries = 5;
    private const int BatchSize = 50;

    private readonly IOutboxStore _store;
    private readonly IPublisher _publisher;
    private readonly IClock _clock;
    private readonly ILogger<DispatchOutboxHandler> _logger;

    public DispatchOutboxHandler(
        IOutboxStore store,
        IPublisher publisher,
        IClock clock,
        ILogger<DispatchOutboxHandler> logger)
    {
        _store = store;
        _publisher = publisher;
        _clock = clock;
        _logger = logger;
    }

    public async Task<int> Handle(DispatchOutboxCommand request, CancellationToken cancellationToken)
    {
        var messages = await _store.GetPendingAsync(MaxRetries, BatchSize, cancellationToken);
        var processed = 0;

        foreach (var message in messages)
        {
            try
            {
                var domainEvent = Deserialize(message);

                await _publisher.Publish(new DomainEventNotification(domainEvent), cancellationToken);
                await _store.MarkProcessedAsync(message.Id, _clock.UtcNow, cancellationToken);
                processed++;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "No se pudo publicar el evento de outbox {OutboxMessageId}", message.Id);
                await _store.MarkFailedAsync(message.Id, exception.Message, cancellationToken);
            }
        }

        return processed;
    }

    private static IDomainEvent Deserialize(OutboxRecord message)
    {
        var eventType = Type.GetType(message.EventType);

        if (eventType is null || !typeof(IDomainEvent).IsAssignableFrom(eventType))
        {
            throw new InvalidOperationException($"No se pudo resolver el tipo de evento '{message.EventType}'.");
        }

        return (IDomainEvent?)JsonSerializer.Deserialize(message.Payload, eventType)
            ?? throw new InvalidOperationException("El evento deserializado es nulo.");
    }
}
