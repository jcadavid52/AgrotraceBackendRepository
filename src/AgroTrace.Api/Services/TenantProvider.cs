using AgroTrace.Application.Ports.Out;

namespace AgroTrace.Api.Services;

/// <summary>
/// Obtiene el tenant del JWT autenticado. No confía en cabeceras enviadas por el cliente.
/// </summary>
public sealed class TenantProvider : ITenantProvider
{
    // Cambia estos nombres si tu proveedor de identidad usa otros claims.
    public const string TenantClaim = "tenant_id";

    private static readonly string[] ClaimAliases = { TenantClaim, "tenantId", "tid" };

    private readonly IHttpContextAccessor _accessor;

    public TenantProvider(IHttpContextAccessor accessor) => _accessor = accessor;

    public string? TenantId
    {
        get
        {
            var principal = _accessor.HttpContext?.User;

            if (principal?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            foreach (var claim in ClaimAliases)
            {
                var value = principal.FindFirst(claim)?.Value;

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }
    }
}
