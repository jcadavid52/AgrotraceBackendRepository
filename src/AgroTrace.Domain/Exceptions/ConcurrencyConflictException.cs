namespace AgroTrace.Domain.Exceptions;

/// <summary>
/// Se lanza cuando otra operación modificó el aggregate entre la lectura y el guardado.
/// </summary>
public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(Exception innerException)
        : base("El recurso fue modificado por otra operación.", innerException)
    {
    }
}
