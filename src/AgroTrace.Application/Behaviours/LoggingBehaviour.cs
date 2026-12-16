using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Application.Behaviours;

public sealed class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;
    private readonly ICurrentUser _currentUser;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public LoggingBehaviour(
        ILogger<LoggingBehaviour<TRequest, TResponse>> logger,
        ICurrentUser currentUser,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _logger = logger;
        _currentUser = currentUser;
        _correlationIdAccessor = correlationIdAccessor;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogInformation(
                "Ejecutando {RequestName} para {User} con correlación {CorrelationId}",
                requestName,
                _currentUser.UserId ?? "anónimo",
                _correlationIdAccessor.CorrelationId);

            var response = await next(cancellationToken);

            _logger.LogInformation("Completado {RequestName}", requestName);

            return response;
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "No se encontró la entidad solicitada. Request: {RequestName}", typeof(TRequest).Name);
            throw;
        }
        catch (AppValidationException ex)
        {
            _logger.LogWarning(ex, "Error de validación en la solicitud. Request: {RequestName}", typeof(TRequest).Name);
            throw;
        }
    }
}
