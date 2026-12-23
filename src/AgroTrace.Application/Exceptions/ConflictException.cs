namespace AgroTrace.Application.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
        : base(code, message, statusCode: 409, title: "Conflicto con el estado actual", errors: errors)
    {
    }
}
