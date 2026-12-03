using AgroTrace.Api.Middleware;
using AgroTrace.Application.Ports.Out;

namespace AgroTrace.Api.Services;

public sealed class CorrelationIdAccessor : ICorrelationIdAccessor
{
    private readonly IHttpContextAccessor _accessor;

    public CorrelationIdAccessor(IHttpContextAccessor accessor) => _accessor = accessor;

    public string CorrelationId =>
        _accessor.HttpContext?.Items[CorrelationIdMiddleware.ItemKey] as string ?? "unknown";
}
