using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Application.PaymentContext.Payments;
using FocaAi.Application.PaymentContext.Payments.Geteway;
using FocaAi.Domain.PaymentContext.Events;
using MediatR;

namespace FocaAi.Application.PaymentContext.Orders.Create;

/// <summary>
/// Handler reativo baseado em evento de domínio (OrderCreatedDomainEvent).
/// Ao criar o pedido, o domínio publica esse evento e aqui iniciamos o fluxo no gateway.
/// A atualização de ExternalReference/PaymentLink pode ocorrer em outro handler/webhook.
/// </summary>
public sealed class PaymentOnOrderCreatedHandler(IPaymentGatewayResolver resolver)
    : INotificationHandler<OrderCreatedDomainEvent>
{
    public async Task Handle(OrderCreatedDomainEvent notification, CancellationToken ct)
    {
        var service = resolver.Resolve(notification.Gateway);

        // Novo overload trabalha com dados mínimos (sem carregar o agregado aqui)
        var result = await service.CreatePaymentAsync(
            notification.OrderId,
            notification.Gateway,
            notification.Total,
            ct
        );

        // Observação: Persistência de ExternalReference/PaymentLink pode ser feita
        // por outro handler/fluxo quando necessário (ex.: webhook de confirmação).
    }
}
