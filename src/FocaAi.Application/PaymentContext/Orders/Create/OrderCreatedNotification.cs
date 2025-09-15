using FocaAi.Domain.PaymentContext.Entities;
using MediatR;

namespace FocaAi.Application.PaymentContext.Orders.Create;

/// <summary>
/// Notificação publicada após a criação de um pedido para iniciar o fluxo de pagamento de forma desacoplada.
/// </summary>
public sealed record OrderCreatedNotification(Order Order, DateTime UtcNow) : INotification;
