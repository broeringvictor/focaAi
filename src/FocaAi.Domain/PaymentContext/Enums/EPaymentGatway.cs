using System.ComponentModel;

namespace FocaAi.Domain.PaymentContext.Enums;

/// <summary>
/// Enum dos gateways de pagamento suportados.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Mapeado para o Value Object <c>PaymentGateway</c> que provê lógica adicional.</description></item>
///   <item><description>Usado em persistência e serialização simples.</description></item>
///   <item><description>Extensível para novos provedores (ex: adicionar novas constantes).</description></item>
/// </list>
/// </summary>
public enum EPaymentGatway
{
    /// <summary>Stripe (cartão, webhooks, reembolsos).</summary>
    Stripe = 1,
    /// <summary>Gateway interno / placeholder AbacatePay.</summary>
    AbacatePay = 2,
    
    Asaas = 3
}