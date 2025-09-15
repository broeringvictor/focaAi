using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.PaymentContext.Enums;

namespace FocaAi.Application.PaymentContext.Payments.Services;

/// <summary>
/// Implementação exemplo para AbacatePay. Substitua pela integração real quando disponível.
/// </summary>
public sealed class AbacatePayPaymentService : IService
{
    public bool Supports(EPaymentGatway gateway) => gateway == EPaymentGatway.AbacatePay;

    public Task<PaymentInitResult> CreatePaymentAsync(Order order, CancellationToken ct)
    {
        // TODO: integrar com AbacatePay e retornar dados reais
        var fakeLink = $"https://pay.abacate.com/session/{order.Id:N}";
        var fakeExternalId = $"ab_{order.Id:N}";
        return Task.FromResult(new PaymentInitResult(fakeLink, fakeExternalId));
    }

    public Task<PaymentInitResult> CreatePaymentAsync(Guid orderId, EPaymentGatway gateway, decimal total, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
