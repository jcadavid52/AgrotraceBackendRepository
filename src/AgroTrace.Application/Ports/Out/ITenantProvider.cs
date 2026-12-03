namespace AgroTrace.Application.Ports.Out;

public interface ITenantProvider
{
    string? TenantId { get; }
}
