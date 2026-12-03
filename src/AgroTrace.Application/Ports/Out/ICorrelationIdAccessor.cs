namespace AgroTrace.Application.Ports.Out;

public interface ICorrelationIdAccessor
{
    string CorrelationId { get; }
}
