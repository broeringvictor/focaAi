using FocaAi.Domain.SharedContext.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Value Object que representa um código de referência curto (6 chars) para correlação / rastreio.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Imutável (record) e validado por regex <c>^[A-Z0-9]{6}$</c>.</description></item>
///   <item><description>Normalizado para maiúsculas, sem espaços.</description></item>
///   <item><description>Factories: <see cref="Create(string)"/> e <see cref="Generate()"/>.</description></item>
///   <item><description>Conversões implícitas para e de <see cref="string"/>.</description></item>
///   <item><description>Pronto para uso como chave externa curta em integrações.</description></item>
/// </list>
/// </summary>
public sealed record ReferenceCode : ValueObject
{
    // Mensagens / pattern
    internal const string RegexPattern = "^[A-Z0-9]{6}$"; // 6 caracteres alfanuméricos
    internal const string RequiredErrorMessage = "Reference code é obrigatório";
    internal const string LengthErrorMessage = "Reference code deve ter exatamente 6 caracteres";
    internal const string InvalidCharsErrorMessage = "Reference code deve conter apenas letras e números";

    #region Constructors

    /// <summary>
    /// Construtor privado para o Entity / ORM
    /// </summary>
    private ReferenceCode() { }

    private ReferenceCode(string value)
    {
        Value = value;
    }

    #endregion

    #region Factories

    /// <summary>
    /// Cria um ReferenceCode a partir de uma string bruta validando tamanho e regex.
    /// </summary>
    public static ReferenceCode Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException(RequiredErrorMessage, nameof(raw));

        var normalized = raw.Trim().ToUpperInvariant();

        if (normalized.Length != 6)
            throw new ArgumentException(LengthErrorMessage, nameof(raw));

        if (!Regex.IsMatch(normalized, RegexPattern))
            throw new ArgumentException(InvalidCharsErrorMessage, nameof(raw));

        return new ReferenceCode(normalized);
    }

    /// <summary>
    /// Gera automaticamente um código de 6 caracteres a partir de um GUID (primeiros 6 hex) em maiúsculas.
    /// </summary>
    public static ReferenceCode Generate()
    {
        // Guid sem traços (N) -> 32 hex. Pegamos os 6 primeiros para o código.
        var code = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        return new ReferenceCode(code);
    }

    public static implicit operator string(ReferenceCode code) => code.Value;
    public static implicit operator ReferenceCode(string raw) => Create(raw);



    #endregion

    #region Properties

    [RegularExpression(RegexPattern, ErrorMessage = InvalidCharsErrorMessage)]
    public string Value { get; private set; } = string.Empty;

    #endregion

    #region Public Methods

    public override string ToString() => Value;

    #endregion

}