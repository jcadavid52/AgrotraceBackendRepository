using AgroTrace.Application.Features.Outbox.DispatchOutbox;
using AgroTrace.Infrastructure.Persistence;
using MediatR;

namespace AgroTrace.Api.Workers;

/// <summary>Adaptador de entrada: dispara periódicamente el caso de uso de despacho del outbox.</summary>
public sealed class OutboxDispatcherWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly PersistenceOptions _options;
    private readonly ILogger<OutboxDispatcherWorker> _logger;

    public OutboxDispatcherWorker(
        IServiceScopeFactory scopeFactory,
        PersistenceOptions options,
        ILogger<OutboxDispatcherWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(Math.Max(1, _options.OutboxPollingIntervalSeconds));

        using var timer = new PeriodicTimer(interval);

        //while (!stoppingToken.IsCancellationRequested &&
        //       await timer.WaitForNextTickAsync(stoppingToken))
        //{
        //    try
        //    {
        //        await using var scope = _scopeFactory.CreateAsyncScope();
        //        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        //        await sender.Send(new DispatchOutboxCommand(), stoppingToken);
        //    }
        //    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        //    {
        //        break;
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError(exception, "Error al despachar el outbox");
        //    }
        //}
    }
}
