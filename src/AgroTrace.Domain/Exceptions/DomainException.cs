namespace AgroTrace.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(
        string code,
        string message,
        string title = "Regla de dominio incumplida",
        IReadOnlyDictionary<string, string[]>? errors = null,
        Exception? inner = null)
        : base(message, inner)
    {
        Code = code;
        Title = title;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public string Code { get; }

    public string Title { get; }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}

public sealed class BusinessRuleException : DomainException
{
    public BusinessRuleException(string code, string message, string? title = null, Exception? inner = null)
        : base(code, message, title ?? "Regla de dominio incumplida", inner: inner)
    {
    }
}
