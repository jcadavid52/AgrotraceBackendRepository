using MediatR;

namespace AgroTrace.Application.Features.Outbox.DispatchOutbox;

// No implementa ICommand a propósito: cada mensaje se marca en su propio guardado,
// así que el lote no debe ir dentro de una única transacción.
public sealed record DispatchOutboxCommand : IRequest<int>;
