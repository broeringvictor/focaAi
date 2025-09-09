using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Representa um código de voucher como ValueObject imutável.
/// <para>Uso principal:</para>
/// <list type="bullet">
///   <item><description>Valor normalizado para letras maiúsculas, sem espaços (6 caracteres alfanuméricos).</description></item>
///   <item><description>Validação aplicada via Create(raw) / Create(raw, amount): obrigatoriedade, tamanho exato e regex.</description></item>
///   <item><description>Possui propriedade Amount (decimal >= 0) para representar valor associado ao voucher.</description></item>
///   <item><description>Métodos principais: Create, Update, WithAmount e implicit conversions.</description></item>
///   <item><description>ToString() devolve o Value.</description></item>
/// </list>
/// </summary>
public sealed record VoucherCode : ValueObject
{
    // Pattern & messages reused (helps tests stay in sync)
    internal const string RegexPattern = "^[A-Z0-9]{6}$";
    internal const string RequiredErrorMessage = "Código é obrigatório";
    internal const string LengthErrorMessage = "O código do voucher deve ter exatamente 6 caracteres";
    internal const string InvalidCharsErrorMessage = "O código do voucher deve conter apenas letras e números";
    internal const string AmountNegativeErrorMessage = "O valor do voucher deve ser maior ou igual a zero";

    #region Constructors

    private VoucherCode() { } // For ORM / serializers

    private VoucherCode(string value, decimal amount)
    {
        Value = value;
        Amount = amount;
    }

    #endregion

    #region Factories

    public static implicit operator string(VoucherCode voucherCode) => voucherCode.Value;

    public static implicit operator VoucherCode(string raw) => Create(raw);

    public VoucherCode Update(string raw) => Create(raw);

    public static VoucherCode Create(string raw) => Create(raw, 0m);

    public static VoucherCode Create(string raw, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(RequiredErrorMessage, nameof(raw));

        var normalized = raw.Trim().ToUpperInvariant();

        if (normalized.Length != 6)
            throw new ArgumentException(LengthErrorMessage, nameof(raw));

        if (!System.Text.RegularExpressions.Regex.IsMatch(normalized, RegexPattern))
            throw new ArgumentException(InvalidCharsErrorMessage, nameof(raw));

        var validAmount = ValidateAmount(amount);

        return new VoucherCode(normalized, validAmount);
    }

    public VoucherCode Update(string raw, decimal amount) => Create(raw, amount);
    public VoucherCode WithAmount(decimal amount) => Create(Value, amount);

    #endregion

    #region Properties

    // Accept only 6 alphanumeric (letters or digits) - normalized to uppercase
    [RegularExpression(RegexPattern, ErrorMessage = InvalidCharsErrorMessage)]
    public string Value { get; private set; } = string.Empty;

    [Range(typeof(decimal), "0", "100", ErrorMessage = AmountNegativeErrorMessage)]
    public decimal Amount { get; private set; }

    #endregion

    #region Public Methods

    // Facilitar os testes. 
    public override string ToString() => Value;

    #endregion

    #region Private Methods

    private static decimal ValidateAmount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException(AmountNegativeErrorMessage, nameof(amount));
        return amount;
    }

    #endregion
}