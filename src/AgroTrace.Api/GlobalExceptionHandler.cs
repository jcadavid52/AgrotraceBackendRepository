using AgroTrace.Application.Exceptions;
using AgroTrace.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AgroTrace.Api;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            return true;
        }

        var (statusCode, title, detail, code, errors) = Map(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Excepción no controlada. CorrelationId={CorrelationId}", httpContext.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Excepción mapeada a {StatusCode}. CorrelationId={CorrelationId}",
                statusCode,
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path,
            Type = $"https://httpstatuses.io/{statusCode}"
        };

        if (code is not null)
        {
            problemDetails.Extensions["code"] = code;
        }

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (errors.Count > 0)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        if (exception is RestrictiveInputFoundException restrictiveEx)
        {
            problemDetails.Extensions["restrictiveInputDetail"] = restrictiveEx.RestrictiveInputDetail;
        }

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }

    private (int StatusCode, string Title, string Detail, string? Code, IReadOnlyDictionary<string, string[]> Errors) Map(
        Exception exception) => exception switch
        {
            InactiveRelatedEntityException ex => (
                Normalize(ex.StatusCode),
                ex.Title,
                GetDetail(ex, ex.Message),
                ex.Code,
                ex.Errors),

            AppException ex => (
                Normalize(ex.StatusCode),
                ex.Title,
                GetDetail(ex, ex.Message),
                ex.Code,
                ex.Errors),

            RestrictiveInputFoundException ex => (
                StatusCodes.Status422UnprocessableEntity,
                ex.Title ?? "Lote bloqueado por período de carencia",
                GetDetail(ex, ex.Message),
                ex.Code,
                ex.Errors),

            DomainException ex => (
                StatusCodes.Status422UnprocessableEntity,
                ex.Title,
                GetDetail(ex, "Regla de negocio incumplida"),
                ex.Code,
                ex.Errors),

            ConcurrencyConflictException => (
                StatusCodes.Status409Conflict,
                "Conflict",
                "El recurso fue modificado por otra operación. Vuelve a cargarlo e inténtalo de nuevo.",
                "CONCURRENCY_CONFLICT",
                new Dictionary<string, string[]>()),

            RepositoryException => (
                StatusCodes.Status500InternalServerError,
                "Repository Error",
                GetDetail(exception, "Error al acceder al repositorio de datos."),
                "REPOSITORY_ERROR",
                new Dictionary<string, string[]>()),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal server error",
                "An unexpected error occurred.",
                null,
                new Dictionary<string, string[]>())
        };

    private static int Normalize(int statusCode) =>
        statusCode is >= 400 and <= 599 ? statusCode : StatusCodes.Status500InternalServerError;

    private string GetDetail(Exception exception, string productionDetail) =>
        _environment.IsDevelopment() ? exception.Message : productionDetail;
}
