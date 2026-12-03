using AgroTrace.Application.Ports.In;
using AgroTrace.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Application.Behaviours;

/// <summary>
/// Reintenta los comandos cuando hay conflicto de concurrencia optimista.
/// Debe registrarse antes de <see cref="TransactionBehaviour{TRequest,TResponse}"/> para que cada
/// reintento abra una transacción nueva y vuelva a leer el aggregate.
/// </summary>
public sealed class ConcurrencyRetryBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int MaxAttempts = 3;

    private readonly ILogger<ConcurrencyRetryBehaviour<TRequest, TResponse>> _logger;

    public ConcurrencyRetryBehaviour(ILogger<ConcurrencyRetryBehaviour<TRequest, TResponse>> logger) =>
        _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITransactionalRequest)
        {
            return await next(cancellationToken);
        }

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await next(cancellationToken);
            }
            catch (ConcurrencyConflictException) when (attempt < MaxAttempts)
            {
                _logger.LogWarning(
                    "Conflicto de concurrencia en {RequestName}, reintento {Attempt} de {MaxAttempts}",
                    typeof(TRequest).Name,
                    attempt + 1,
                    MaxAttempts);

                await Task.Delay(TimeSpan.FromMilliseconds(50 * attempt), cancellationToken);
            }
        }
    }
}
