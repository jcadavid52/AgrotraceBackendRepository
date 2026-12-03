namespace AgroTrace.Application.Ports.Out;

/// <summary>Puerto de salida: comprobación de disponibilidad de la base de datos.</summary>
public interface IDatabaseHealth
{
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
}
