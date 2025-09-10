using FocaAi.Domain.SharedContext.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Value Object que representa um identificador externo (referência do gateway / provedor) usado para reconciliação.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Imutável (record) com validação de formato.</description></item>
///   <item><description>Normalização opcional para maiúsculas (configurada internamente).</description></item>
///   <item><description>Regex padrão aceita letras, números, hífen e underscore: <c>^[A-Z0-9_-]{6,40}$</c>.</description></item>
///   <item><description>Factores: <see cref="Create(string)"/>, <see cref="Generate(int)"/>.</description></item>
///   <item><description>Conversões implícitas para e de <see cref="string"/>.</description></item>
///   <item><description>Indicada para armazenar IDs de sessão, intent ou invoice retornados pelo gateway.</description></item>
/// </list>
/// </summary>
public sealed record ExternalReference : ValueObject
{
    #region Constants / Messages
    internal const string RegexPattern = "^[A-Z0-9_-]{6,40}$";
    internal const string RequiredErrorMessage = "External reference é obrigatória";
    internal const string LengthErrorMessage = "External reference deve ter entre 6 e 40 caracteres";
    internal const string InvalidCharsErrorMessage = "External reference contém caracteres inválidos";
    #endregion

    #region Constructors
    private ExternalReference() { }
    private ExternalReference(string value) { Value = value; }
    #endregion

    #region Factories
    /// <summary>Cria a partir de string bruta, validando comprimento e padrão.</summary>
    public static ExternalReference Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(RequiredErrorMessage, nameof(raw));

        var normalized = raw.Trim().ToUpperInvariant();
        if (normalized.Length < 6 || normalized.Length > 40)
            throw new ArgumentException(LengthErrorMessage, nameof(raw));
        if (!Regex.IsMatch(normalized, RegexPattern))
            throw new ArgumentException(InvalidCharsErrorMessage, nameof(raw));

        return new ExternalReference(normalized);
    }

    /// <summary>
    /// Gera uma referência pseudo-aleatória de tamanho definido (default 16) baseada em GUID.
    /// </summary>
    /// <param name="length">Tamanho desejado entre 6 e 32.</param>
    public static ExternalReference Generate(int length = 16)
    {
        if (length < 6) length = 6; else if (length > 32) length = 32;
        var raw = Guid.NewGuid().ToString("N").ToUpperInvariant(); // 32 hex
        var value = raw[..length];
        return new ExternalReference(value);
    }

    public static implicit operator string(ExternalReference reference) => reference.Value;
    public static implicit operator ExternalReference(string raw) => Create(raw);

    /// <summary>Atualiza retornando nova instância.</summary>
    public ExternalReference Update(string raw) => Create(raw);
    #endregion

    #region Properties
    [RegularExpression(RegexPattern, ErrorMessage = InvalidCharsErrorMessage)]
    public string Value { get; private set; } = string.Empty;
    #endregion

    #region Public Methods
    public override string ToString() => Value;
    #endregion
}