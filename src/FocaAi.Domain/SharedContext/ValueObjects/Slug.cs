using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace FocaAi.Domain.SharedContext.ValueObjects;

public sealed record Slug : ValueObject
{
    private const string Pattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";
    private const string RequiredErrorMessage = "Slug é obrigatório";
    private const string InvalidErrorMessage = "Slug contém caracteres inválidos";
    private const int SeoDescriptionMaxLength = 160;
    private const string SeoDescriptionTooLongMessage = "SeoDescription excede o tamanho máximo de 160 caracteres";

    #region Constructors
    private Slug() { }
    private Slug(string value) => Value = value;
    private Slug(string value, string? seoDescription)
    {
        Value = value;
        SeoDescription = seoDescription;
    }
    #endregion

    #region Factories
    public static Slug Create(string? input)
        => Create(input, null);

    public static Slug Create(string? input, string? seoDescription)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException(RequiredErrorMessage, nameof(input));

        var normalized = Normalize(input);

        if (normalized.Length == 0)
            throw new ArgumentException(InvalidErrorMessage, nameof(input));

        if (!System.Text.RegularExpressions.Regex.IsMatch(normalized, Pattern))
            throw new ArgumentException(InvalidErrorMessage, nameof(input));

        var normalizedDesc = NormalizeSeoDescription(seoDescription);

        return new Slug(normalized, normalizedDesc);
    }

    public static implicit operator string(Slug slug) => slug.Value;
    public static implicit operator Slug(string raw) => Create(raw);
    #endregion

    #region Properties
    [Required(ErrorMessage = RequiredErrorMessage)]
    [RegularExpression(Pattern, ErrorMessage = InvalidErrorMessage)]
    public string Value { get; private set; } = string.Empty;

    [MaxLength(SeoDescriptionMaxLength, ErrorMessage = SeoDescriptionTooLongMessage)]
    public string? SeoDescription { get; private set; }
    #endregion

    #region Public Methods
    /// <summary>
    /// Atualiza apenas o valor (texto base) do Slug, preservando a descrição SEO atual.
    /// </summary>
    public Slug UpdateValue(string raw) => Create(raw, SeoDescription);

    /// <summary>
    /// Atualiza apenas a descrição SEO (meta description) preservando o valor atual do Slug.
    /// </summary>
    public Slug UpdateSeo(string? seoDescription) => Create(Value, seoDescription);

    /// <summary>
    /// Atualiza simultaneamente o valor do Slug e a descrição SEO.
    /// </summary>
    public Slug Update(string raw, string? seoDescription) => Create(raw, seoDescription);


    public override string ToString() => Value;
    #endregion

    private static string Normalize(string value)
    {
        var lower = value.Trim().ToLowerInvariant();
        var noAccents = RemoveDiacritics(lower);

        Span<char> buffer = stackalloc char[noAccents.Length];
        var length = 0;
        var lastWasHyphen = false;

        foreach (var c in noAccents)
        {
            if (char.IsWhiteSpace(c) || c == '_' || c == '/' || c == '\\' || c == '.')
            {
                if (!lastWasHyphen && length > 0)
                {
                    buffer[length++] = '-';
                    lastWasHyphen = true;
                }
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                buffer[length++] = c;
                lastWasHyphen = false;
                continue;
            }

            // Accept hyphen explicitly (collapse multiples)
            if (c == '-')
            {
                if (!lastWasHyphen && length > 0)
                {
                    buffer[length++] = '-';
                    lastWasHyphen = true;
                }
                continue;
            }
            // Ignore all other characters (specials)
        }

        // Trim trailing hyphen if any
        if (length > 0 && buffer[length - 1] == '-')
            length--;

        return length == 0 ? string.Empty : new string(buffer.Slice(0, length));
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(capacity: normalized.Length);

        foreach (var c in normalized)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string? NormalizeSeoDescription(string? desc)
    {
        if (string.IsNullOrWhiteSpace(desc))
            return null;

        var trimmed = desc.Trim();
        // Colapsar múltiplos espaços
        var sb = new StringBuilder(trimmed.Length);
        bool lastSpace = false;
        int count = 0;

        foreach (var ch in trimmed)
        {
            if (char.IsWhiteSpace(ch))
            {
                if (!lastSpace)
                {
                    sb.Append(' ');
                    lastSpace = true;
                    count++;
                }
            }
            else
            {
                sb.Append(ch);
                lastSpace = false;
                count++;
            }
            if (count > SeoDescriptionMaxLength)
                throw new ArgumentException(SeoDescriptionTooLongMessage, nameof(desc));
        }

        var result = sb.ToString();
        return result.Length == 0 ? null : result;
    }
}