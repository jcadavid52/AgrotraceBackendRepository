namespace AgroTrace.Application.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string code, string message)
        : base(code, message, statusCode: 409, title: "Conflicto con el estado actual")
    {
    }
}
