using System.Security.Claims;
using AgroTrace.Application.Ports.Out;

namespace AgroTrace.Api.Services;

public sealed class EntraIdCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public EntraIdCurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public string? UserId =>
        Principal?.FindFirst("oid")?.Value
        ?? Principal?.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;

    public string? UserName => Principal?.Identity?.Name;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public IReadOnlyCollection<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray() ?? Array.Empty<string>();
}
