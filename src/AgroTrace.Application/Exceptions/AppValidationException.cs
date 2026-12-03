namespace AgroTrace.Application.Exceptions;

public sealed class AppValidationException : AppException
{
    public AppValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base(
            code: "VALIDATION_FAILED",
            message: "Uno o más campos no son válidos.",
            statusCode: 400,
            title: "Error de validación",
            errors: errors)
    {
    }
}
