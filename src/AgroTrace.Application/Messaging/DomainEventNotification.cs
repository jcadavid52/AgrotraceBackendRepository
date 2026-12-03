using AgroTrace.Domain.Common;
using MediatR;

namespace AgroTrace.Application.Messaging;

/// <summary>
/// Envoltorio MediatR para despachar eventos de dominio sin que el Dominio conozca MediatR.
/// </summary>
public sealed record DomainEventNotification(IDomainEvent Event) : INotification;
