using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Value Object que encapsula o gateway de pagamento suportado.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Imutável e exposto via instâncias singleton (<see cref="Stripe"/>, <see cref="AbacatePay"/>).</description></item>
///   <item><description>Conversões implícitas para e de <see cref="EPaymentGatway"/>.</description></item>
///   <item><description>Factories principais: <see cref="Create(EPaymentGatway)"/>, <see cref="Parse(string)"/>, <see cref="TryParse(string?, out PaymentGateway?)"/>, <see cref="FromInt(int)"/>, <see cref="FromName(string)"/>.</description></item>
///   <item><description>Métodos de capacidade: <see cref="SupportsRefunds"/> e <see cref="SupportsWebhookConfirmation"/>.</description></item>
///   <item><description>Lista agregada <see cref="All"/> para iteração (estilo Enumeration).</description></item>
///   <item><description>Validação centralizada e mensagens consistentes.</description></item>
/// </list>
/// </summary>
public sealed record PaymentGateway : ValueObject
{
    #region Constants / Messages
    /// <summary>Mensagem lançada quando o valor bruto está vazio ou nulo.</summary>
    internal const string RequiredErrorMessage = "Gateway é obrigatório";
    /// <summary>Mensagem lançada quando o valor não corresponde a um enum definido.</summary>
    internal const string InvalidErrorMessage = "Gateway inválido";
    #endregion

    #region Static Instances
    /// <summary>
    /// Instância singleton representando o gateway Stripe.
    /// </summary>
    public static readonly PaymentGateway Stripe = new(EPaymentGatway.Stripe);
    /// <summary>
    /// Instância singleton representando o gateway interno / placeholder AbacatePay.
    /// </summary>
    public static readonly PaymentGateway AbacatePay = new(EPaymentGatway.AbacatePay);

    private static readonly IReadOnlyList<PaymentGateway> _all = new[] { Stripe, AbacatePay };
    /// <summary>
    /// Coleção imutável de todos os gateways suportados.
    /// </summary>
    public static IReadOnlyList<PaymentGateway> All => _all; // value objects - immutable
    #endregion

    #region Constructors
    private PaymentGateway() { }
    private PaymentGateway(EPaymentGatway selected) { Selected = selected; }
    #endregion

    #region Factories
    /// <summary>
    /// Cria uma instância validando o enum informado.
    /// Usa internamente o singleton correspondente.
    /// </summary>
    public static PaymentGateway Create(EPaymentGatway selected)
    {
        EnsureDefined(selected);
        return _all.First(pg => pg.Selected == selected);
    }

    /// <summary>
    /// Constrói a partir do valor inteiro do enum.
    /// </summary>
    /// <exception cref="ArgumentException">Se o valor não corresponder a um enum válido.</exception>
    public static PaymentGateway FromInt(int value)
    {
        if (!Enum.IsDefined(typeof(EPaymentGatway), value))
            throw new ArgumentException(InvalidErrorMessage, nameof(value));
        return Create((EPaymentGatway)value);
    }

    /// <summary>
    /// Faz o parse a partir de texto (case-insensitive).
    /// </summary>
    /// <param name="raw">Nome do enum ou equivalente.</param>
    /// <exception cref="ArgumentException">Quando vazio / inválido.</exception>
    public static PaymentGateway Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(RequiredErrorMessage, nameof(raw));
        if (Enum.TryParse<EPaymentGatway>(raw.Trim(), true, out var parsed) && Enum.IsDefined(typeof(EPaymentGatway), parsed))
            return Create(parsed);
        throw new ArgumentException(InvalidErrorMessage, nameof(raw));
    }

    /// <summary>
    /// Versão segura de <see cref="Parse"/> que não lança exceção.
    /// </summary>
    /// <param name="raw">Entrada textual.</param>
    /// <param name="gateway">Instância resultante ou null.</param>
    /// <returns>true se o parse obteve sucesso.</returns>
    public static bool TryParse(string? raw, out PaymentGateway? gateway)
    {
        gateway = null;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        if (!Enum.TryParse<EPaymentGatway>(raw.Trim(), true, out var parsed)) return false;
        if (!Enum.IsDefined(typeof(EPaymentGatway), parsed)) return false;
        gateway = Create(parsed);
        return true;
    }

    /// <summary>
    /// Alias para <see cref="Parse"/> mantendo semântica expressiva.
    /// </summary>
    public static PaymentGateway FromName(string name) => Parse(name);

    /// <summary>
    /// Retorna uma nova instância (singleton) com o novo enum.
    /// </summary>
    public PaymentGateway Update(EPaymentGatway newValue) => Create(newValue);

    /// <summary>Conversão implícita para o enum subjacente.</summary>
    public static implicit operator EPaymentGatway(PaymentGateway g) => g.Selected;
    /// <summary>Conversão implícita a partir do enum.</summary>
    public static implicit operator PaymentGateway(EPaymentGatway g) => Create(g);
    #endregion

    #region Properties
    /// <summary>
    /// Enum ‘cru’ representando o gateway selecionado.
    /// </summary>
    public EPaymentGatway Selected { get; private set; }

    /// <summary>True se gateway é Stripe.</summary>
    public bool IsStripe => Selected == EPaymentGatway.Stripe;
    /// <summary>True se gateway é AbacatePay.</summary>
    public bool IsAbacatePay => Selected == EPaymentGatway.AbacatePay;
    #endregion

    #region Public Methods
    /// <summary>
    /// Indica se o gateway suporta fluxo de estorno (refund) nativo.
    /// </summary>
    public bool SupportsRefunds() => Selected switch
    {
        EPaymentGatway.Stripe => true,
        EPaymentGatway.AbacatePay => false,
        _ => false
    };

    /// <summary>
    /// Indica se o gateway expõe webhook de confirmação assíncrona.
    /// </summary>
    public bool SupportsWebhookConfirmation() => Selected switch
    {
        EPaymentGatway.Stripe => true,
        EPaymentGatway.AbacatePay => false,
        _ => false
    };

    /// <summary>
    /// Representação textual (nome do enum).
    /// </summary>
    public override string ToString() => Selected.ToString();
    #endregion

    #region Private Methods
    private static void EnsureDefined(EPaymentGatway value)
    {
        if (!Enum.IsDefined(typeof(EPaymentGatway), value))
            throw new ArgumentException(InvalidErrorMessage, nameof(value));
    }
    #endregion

}