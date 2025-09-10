namespace FocaAi.Domain.PaymentContext.Enums;

/// <summary>
/// Enum representando os estados de um pedido.
/// <para>Fluxo típico:</para>
/// <list type="bullet">
///   <item><description><see cref="WaitingPayment"/>: aguardando início/registro de pagamento.</description></item>
///   <item><description><see cref="WaitingConfirmation"/>: aguardando confirmação assíncrona (webhook, conciliador).</description></item>
///   <item><description><see cref="ConfirmedPayment"/>: pagamento aprovado / capturado.</description></item>
///   <item><description><see cref="Cancelled"/>: cancelado antes da confirmação (fluxo terminal).</description></item>
///   <item><description><see cref="Refunded"/>: estornado após confirmação (fluxo terminal).</description></item>
/// </list>
/// </summary>
public enum EOrderStatus
{
    /// <summary>Aguardando pagamento inicial.</summary>
    WaitingPayment = 1,
    /// <summary>Aguardando confirmação do provedor.</summary>
    WaitingConfirmation = 2,
    /// <summary>Pagamento confirmado.</summary>
    ConfirmedPayment = 3,
    /// <summary>Pedido cancelado (terminal).</summary>
    Cancelled = 4,
    /// <summary>Pedido estornado (terminal).</summary>
    Refunded = 5,
}