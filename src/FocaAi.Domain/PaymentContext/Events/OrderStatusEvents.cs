using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.SharedContext.Events.Abstractions;

namespace FocaAi.Domain.PaymentContext.Events;

// Um evento por status de EOrderStatus
public sealed record OrderWaitingPaymentDomainEvent(Guid OrderId, DateTime OccurredAtUtc) : IDomainEvent;
public sealed record OrderWaitingConfirmationDomainEvent(Guid OrderId, DateTime OccurredAtUtc) : IDomainEvent;
public sealed record OrderConfirmedPaymentDomainEvent(Guid OrderId, DateTime OccurredAtUtc) : IDomainEvent;
public sealed record OrderCancelledDomainEvent(Guid OrderId, DateTime OccurredAtUtc) : IDomainEvent;
public sealed record OrderRefundedDomainEvent(Guid OrderId, DateTime OccurredAtUtc) : IDomainEvent;

// Evento genérico opcional (pode ser útil para log / auditoria)
public sealed record OrderStatusChangedDomainEvent(
    Guid OrderId,
    EOrderStatus PreviousStatus,
    EOrderStatus CurrentStatus,
    DateTime OccurredAtUtc) : IDomainEvent;

