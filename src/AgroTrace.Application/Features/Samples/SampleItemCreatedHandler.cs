using AgroTrace.Application.Messaging;
using AgroTrace.Domain.Samples.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Application.Features.Samples;

// SAMPLE: manejador de ejemplo para un evento de dominio.
public sealed class SampleItemCreatedHandler : INotificationHandler<DomainEventNotification>
{
    private readonly ILogger<SampleItemCreatedHandler> _logger;

    public SampleItemCreatedHandler(ILogger<SampleItemCreatedHandler> logger) => _logger = logger;

    public Task Handle(DomainEventNotification notification, CancellationToken cancellationToken)
    {
        if (notification.Event is SampleItemCreatedEvent created)
        {
            _logger.LogInformation(
                "Elemento de ejemplo creado: {SampleId} - {Name}",
                created.AggregateId,
                created.Name);
        }

        return Task.CompletedTask;
    }
}
