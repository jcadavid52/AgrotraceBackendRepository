namespace AgroTrace.Application.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string code, string message)
        : base(code, message, statusCode: 404, title: "Recurso no encontrado")
    {
    }
}
