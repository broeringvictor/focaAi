using FocaAi.Domain.PaymentContext.Enums; 
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Value Object que encapsula o status de um pedido.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Imutável (record) com instâncias singleton para cada valor.</description></item>
///   <item><description>Regras de transição básicas entre estados (válidas documentadas em <see cref="CanTransitionTo(EOrderStatus)"/>).</description></item>
///   <item><description>Métodos de fábrica: <see cref="Create(EOrderStatus)"/>, <see cref="FromInt(int)"/>, <see cref="Parse(string)"/>, <see cref="TryParse(string?, out OrderStatus?)"/>.</description></item>
///   <item><description>Conveniences booleanas (ex: <see cref="IsWaitingPayment"/>, <see cref="IsTerminal"/>).</description></item>
/// </list>
/// </summary>
public sealed record OrderStatus : ValueObject
{
    #region Constants / Messages
    internal const string RequiredErrorMessage = "Status é obrigatório";
    internal const string InvalidErrorMessage = "Status inválido";
    internal const string InvalidTransitionMessage = "Transição de status inválida";
    #endregion

    #region Static Instances
    public static readonly OrderStatus WaitingPayment = new(EOrderStatus.WaitingPayment);
    public static readonly OrderStatus WaitingConfirmation = new(EOrderStatus.WaitingConfirmation);
    public static readonly OrderStatus ConfirmedPayment = new(EOrderStatus.ConfirmedPayment);
    public static readonly OrderStatus Cancelled = new(EOrderStatus.Cancelled);
    public static readonly OrderStatus Refunded = new(EOrderStatus.Refunded);

    private static readonly IReadOnlyList<OrderStatus> _All = new[] { WaitingPayment, WaitingConfirmation, ConfirmedPayment, Cancelled, Refunded };
    /// <summary>Lista imutável de todos os status.</summary>
    public static IReadOnlyList<OrderStatus> All => _All;
    #endregion

    #region Constructors
    private OrderStatus() { }
    private OrderStatus(EOrderStatus value) { Value = value; }
    #endregion

    #region Factories
    public static OrderStatus Create(EOrderStatus value)
    {
        EnsureDefined(value);
        return _All.First(s => s.Value == value);
    }

    public static OrderStatus FromInt(int raw)
    {
        if (!Enum.IsDefined(typeof(EOrderStatus), raw))
            throw new ArgumentException(InvalidErrorMessage, nameof(raw));
        return Create((EOrderStatus)raw);
    }

    public static OrderStatus Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(RequiredErrorMessage, nameof(raw));
        if (Enum.TryParse<EOrderStatus>(raw.Trim(), true, out var parsed) && Enum.IsDefined(typeof(EOrderStatus), parsed))
            return Create(parsed);
        throw new ArgumentException(InvalidErrorMessage, nameof(raw));
    }

    public static bool TryParse(string? raw, out OrderStatus? status)
    {
        status = null;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        if (!Enum.TryParse<EOrderStatus>(raw.Trim(), true, out var parsed)) return false;
        if (!Enum.IsDefined(typeof(EOrderStatus), parsed)) return false;
        status = Create(parsed);
        return true;
    }

    public OrderStatus Update(EOrderStatus next) => Create(next);

    public static implicit operator EOrderStatus(OrderStatus s) => s.Value;
    public static implicit operator OrderStatus(EOrderStatus s) => Create(s);
    #endregion

    #region Properties
    /// <summary>Status subjacente.</summary>
    public EOrderStatus Value { get; private set; }

    public bool IsWaitingPayment => Value == EOrderStatus.WaitingPayment;
    public bool IsWaitingConfirmation => Value == EOrderStatus.WaitingConfirmation;
    public bool IsConfirmed => Value == EOrderStatus.ConfirmedPayment;
    public bool IsCancelled => Value == EOrderStatus.Cancelled;
    public bool IsRefunded => Value == EOrderStatus.Refunded;

    /// <summary>Indica se é estado terminal.</summary>
    public bool IsTerminal => IsCancelled || IsRefunded;
    #endregion

    #region Public Methods
    /// <summary>
    /// Verifica se a transição para o novo status é permitida.
    /// Regras default:
    /// <list type="bullet">
    ///   <item><description>WaitingPayment -> WaitingConfirmation | Cancelled</description></item>
    ///   <item><description>WaitingConfirmation -> ConfirmedPayment | Cancelled</description></item>
    ///   <item><description>ConfirmedPayment -> Refunded</description></item>
    ///   <item><description>Cancelled e Refunded são finais (sem transições)</description></item>
    /// </list>
    /// </summary>
    public bool CanTransitionTo(EOrderStatus next) => Value switch
    {
        EOrderStatus.WaitingPayment => next is EOrderStatus.WaitingConfirmation or EOrderStatus.Cancelled,
        EOrderStatus.WaitingConfirmation => next is EOrderStatus.ConfirmedPayment or EOrderStatus.Cancelled,
        EOrderStatus.ConfirmedPayment => next is EOrderStatus.Refunded,
        EOrderStatus.Cancelled => false,
        EOrderStatus.Refunded => false,
        _ => false
    };

    /// <summary>
    /// Aplica transição validando regra. Lança se inválida.
    /// </summary>
    public OrderStatus TransitionTo(EOrderStatus next)
    {
        if (!CanTransitionTo(next))
            throw new InvalidOperationException(InvalidTransitionMessage);
        return Create(next);
    }

    public override string ToString() => Value.ToString();
    #endregion

    #region Private Methods
    private static void EnsureDefined(EOrderStatus value)
    {
        if (!Enum.IsDefined(typeof(EOrderStatus), value))
            throw new ArgumentException(InvalidErrorMessage, nameof(value));
    }
    #endregion
}