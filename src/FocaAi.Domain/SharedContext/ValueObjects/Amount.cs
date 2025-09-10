namespace FocaAi.Domain.SharedContext.ValueObjects;

using System.ComponentModel.DataAnnotations;
using System.Globalization;

/// <summary>
/// Representa um valor monetário imutável (decimal) normalizado para 2 casas decimais.
/// <para>Uso principal:</para>
/// <list type="bullet">
///   <item><description>Criar via Amount.Create(amount) ou Amount.Create(string).</description></item>
///   <item><description>Internamente arredonda para 2 casas decimais (MidpointRounding.AwayFromZero).</description></item>
///   <item><description>Garante valor não negativo (throws se &lt; 0).</description></item>
///   <item><description>Métodos utilitários: Increase, Decrease, Multiply, Percentage e IsZero.</description></item>
///   <item><description>Operadores implícitos para conversão com decimal.</description></item>
///   <item><description>Imutável: qualquer alteração retorna nova instância.</description></item>
/// </list>
/// </summary>
public sealed record Amount : ValueObject
{
    // Mensagens / constantes
    internal const string NegativeErrorMessage = "Preço não pode ser negativo";
    internal const string InvalidValueErrorMessage = "Valor inválido";
    internal const string InvalidFormatErrorMessage = "Formato numérico inválido";
    internal const string DeltaNegativeErrorMessage = "Delta não pode ser negativo";
    internal const string FactorNegativeErrorMessage = "Fator não pode ser negativo";
    internal const string PercentNegativeErrorMessage = "Percentual não pode ser negativo";
    internal const int Scale = 2;

    #region Constructors

    private Amount() { } // ORM / serializers

    private Amount(decimal value)
    {
        Value = value;
    }

    #endregion

    #region Factories

    public static Amount Create(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException(NegativeErrorMessage, nameof(amount));

        var normalized = Normalize(amount);
        return new Amount(normalized);
    }

    public static Amount Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(InvalidValueErrorMessage, nameof(raw));

        // Rejeita explicitamente formatos com vírgula para garantir comportamento consistente em qualquer cultura.
        if (raw.Contains(','))
            throw new ArgumentException(InvalidFormatErrorMessage, nameof(raw));

        if (!decimal.TryParse(raw, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.InvariantCulture, out var parsed))
            throw new ArgumentException(InvalidFormatErrorMessage, nameof(raw));

        return Create(parsed);
    }

    public static Amount Zero => new(0m);

    public static implicit operator decimal(Amount amount) => amount.Value;
    public static implicit operator Amount(decimal amount) => Create(amount);

    #endregion

    #region Properties

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = NegativeErrorMessage)]
    public decimal Value { get; private set; }

    public bool IsZero => Value == 0m;

    #endregion

    #region Public Methods

    public Amount Update(decimal newAmount) => Create(newAmount);

    public Amount Increase(decimal delta) => Create(Value + delta);

    public Amount Decrease(decimal delta)
    {
        if (delta < 0)
            throw new ArgumentException(DeltaNegativeErrorMessage, nameof(delta));

        var result = Value - delta;
        if (result < 0)
            throw new ArgumentException(NegativeErrorMessage);
        return Create(result);
    }

    public Amount Multiply(decimal factor)
    {
        if (factor < 0)
            throw new ArgumentException(FactorNegativeErrorMessage, nameof(factor));
        return Create(Value * factor);
    }

    public Amount Percentage(decimal percent)
    {
        if (percent < 0)
            throw new ArgumentException(PercentNegativeErrorMessage, nameof(percent));
        return Create(Value * (percent / 100m));
    }

    public override string ToString() => Value.ToString($"F{Scale}", CultureInfo.InvariantCulture);

    #endregion

    #region Private Methods

    private static decimal Normalize(decimal amount)
        => decimal.Round(amount, Scale, MidpointRounding.AwayFromZero);

    #endregion
}