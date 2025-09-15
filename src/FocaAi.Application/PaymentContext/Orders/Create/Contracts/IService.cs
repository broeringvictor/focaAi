using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.PaymentContext.Enums;

namespace FocaAi.Application.PaymentContext.Orders.Create.Contracts;

/// <summary>
/// Contrato para serviços de integração com gateways de pagamento.
/// Cada implementação deve conhecer um gateway específico (ex.: Stripe, AbacatePay).
/// </summary>
public interface IService
{
    /// <summary>
    /// Indica se a implementação atende o gateway informado.
    /// </summary>
    bool Supports(EPaymentGatway gateway);

    /// <summary>
    /// Inicia o pagamento no gateway externo para o pedido informado.
    /// Retorna informações úteis como link de pagamento e um id externo.
    /// </summary>
    Task<PaymentInitResult> CreatePaymentAsync(Order order, CancellationToken ct);

    /// <summary>
    /// Overload que inicia o pagamento usando apenas dados mínimos vindos do evento de domínio.
    /// Útil para evitar carregar o agregado neste estágio.
    /// </summary>
    Task<PaymentInitResult> CreatePaymentAsync(Guid orderId, EPaymentGatway gateway, decimal total, CancellationToken ct);
}

/// <summary>
/// Resultado da inicialização do pagamento no gateway externo.
/// </summary>
public sealed record PaymentInitResult(string? PaymentLink, string? ExternalReferenceId);