using MediatR;

namespace AgroTrace.Application.Ports.In;

/// <summary>Marca los requests que deben ejecutarse dentro de una transacción.</summary>
public interface ITransactionalRequest
{
}

/// <summary>Comando sin respuesta.</summary>
public interface ICommand : IRequest, ITransactionalRequest
{
}

/// <summary>Comando con respuesta. No implementa IRequest no genérico para evitar la sobrecarga Send sin respuesta.</summary>
public interface ICommand<out TResponse> : IRequest<TResponse>, ITransactionalRequest
{
}
