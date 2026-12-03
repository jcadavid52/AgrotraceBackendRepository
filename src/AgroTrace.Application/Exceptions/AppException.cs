namespace AgroTrace.Application.Exceptions;

/// <summary>
/// Error esperado de un caso de uso. El handler HTTP lo traduce a ProblemDetails sin conocer el tipo concreto.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(
        string code,
        string message,
        int statusCode = 409,
        string title = "Error de aplicación",
        IReadOnlyDictionary<string, string[]>? errors = null,
        Exception? inner = null)
        : base(message, inner)
    {
        Code = code;
        Title = title;
        StatusCode = statusCode;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public string Code { get; }

    public string Title { get; }

    public int StatusCode { get; }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
