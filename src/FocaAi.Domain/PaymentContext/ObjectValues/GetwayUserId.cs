using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.SharedContext.ValueObjects;
using System.Text.Json.Serialization;

namespace FocaAi.Domain.PaymentContext.ObjectValues;

/// <summary>
/// Identificador do cliente no provedor de pagamentos (por gateway).
/// <list type="bullet">
///   <item><description>Contém o gateway alvo (<see cref="EPaymentGatway"/>) e o identificador externo do cliente (<see cref="CustomerId"/>).</description></item>
///   <item><description>Normaliza e valida o <c>CustomerId</c> (Trim; 3-128; somente letras, dígitos, '-', '_', '.').</description></item>
///   <item><description>Factories: <see cref="Create(EPaymentGatway,string)"/> e <see cref="TryCreate(EPaymentGatway,string?, out GetwayUserId?)"/>.</description></item>
///   <item><description>Imutável: <see cref="Update(string)"/> retorna nova instância.</description></item>
/// </list>
/// </summary>
public sealed record GetwayUserId : ValueObject
{
    #region Constants
    internal const int MinLength = 3;
    internal const int MaxLength = 128;
    internal const string Pattern = "^[a-zA-Z0-9._-]+$";
    internal const string RequiredMessage = "CustomerId é obrigatório";
    internal const string LengthMessage = "CustomerId deve ter entre 3 e 128 caracteres";
    internal const string InvalidCharsMessage = "CustomerId contém caracteres inválidos";
    #endregion

    #region Constructors
    private GetwayUserId() { }

    [JsonConstructor]
    private GetwayUserId(EPaymentGatway gateway, string customerId)
    {
        Gateway = gateway;
        CustomerId = customerId;
    }
    #endregion

    #region Factories
    public static GetwayUserId Create(EPaymentGatway gateway, string customerId)
    {
        var normalized = Normalize(customerId);
        ValidateCustomerId(normalized);
        return new GetwayUserId(gateway, normalized);
    }

    public static bool TryCreate(EPaymentGatway gateway, string? customerId, out GetwayUserId? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(customerId)) return false;
        var normalized = Normalize(customerId);
        if (!IsValid(normalized)) return false;
        result = new GetwayUserId(gateway, normalized);
        return true;
    }
    #endregion

    #region Properties
    [Required]
    [JsonInclude]
    public EPaymentGatway Gateway { get; private set; }

    [Required(ErrorMessage = RequiredMessage)]
    [MinLength(MinLength, ErrorMessage = LengthMessage)]
    [MaxLength(MaxLength, ErrorMessage = LengthMessage)]
    [RegularExpression(Pattern, ErrorMessage = InvalidCharsMessage)]
    [JsonInclude]
    public string CustomerId { get; private set; } = string.Empty;
    #endregion

    #region Public Methods
    public GetwayUserId Update(string newCustomerId)
    {
        var normalized = Normalize(newCustomerId);
        ValidateCustomerId(normalized);
        return new GetwayUserId(Gateway, normalized);
    }

    public override string ToString() => $"{Gateway}:{CustomerId}";

    public static implicit operator string(GetwayUserId id) => id.CustomerId;
    #endregion

    #region Private Methods
    private static string Normalize(string value) => value.Trim();

    private static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        if (value.Length < MinLength || value.Length > MaxLength) return false;
        return Regex.IsMatch(value, Pattern);
    }

    private static void ValidateCustomerId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(RequiredMessage, nameof(value));
        if (value.Length < MinLength || value.Length > MaxLength)
            throw new ArgumentException(LengthMessage, nameof(value));
        if (!Regex.IsMatch(value, Pattern))
            throw new ArgumentException(InvalidCharsMessage, nameof(value));
    }
    #endregion
}