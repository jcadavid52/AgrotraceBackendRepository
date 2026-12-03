namespace AgroTrace.Domain.Common;

/// <summary>
/// Reloj del dominio. Permite que reglas temporales y eventos no dependan de DateTimeOffset.UtcNow.
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
