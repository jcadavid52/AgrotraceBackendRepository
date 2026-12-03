using MediatR;

namespace AgroTrace.Application.Ports.In;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
