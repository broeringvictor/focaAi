using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using System.Globalization;
using System.Text;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Value Object que representa uma referência normativa imutável.
/// Igualdade automática do record baseada apenas em NormalizedKey (parâmetro primário).
/// </summary>
public sealed record Law(string NormalizedKey) : ValueObject
{
    #region Constructors
    private Law() : this(string.Empty) { } // EF / serializers
    #endregion

    #region Factories
    /// <summary>
    /// Fábrica principal.
    /// </summary>
    public static Law Create(
        LawSource source,
        string instrumentNumber,
        string? article,
        LawSubdivisionType? subdivisionType,
        string? subdivisionValue)
    {
        var inst = Norm(instrumentNumber);
        if (string.IsNullOrWhiteSpace(inst))
            throw new ArgumentException("InstrumentNumber is required", nameof(instrumentNumber));

        var artNumber = ParseNullableInt(article);
        var subRaw = NormOrNull(subdivisionValue);
        if (subdivisionType == LawSubdivisionType.CAPUT)
            subRaw = null;

        // NOVO: valor de exibição padronizado (ex: incisos em ROMANO maiúsculo)
        var displaySubVal = GetDisplaySubdivisionValue(subdivisionType, subRaw);

        var subNormalized = NormalizeSubdivisionValue(subdivisionType, subRaw);
        var canonical = BuildCanonical(source, inst, artNumber, subdivisionType, displaySubVal); // usar display
        var normalizedKey = BuildNormalizedKey(source, inst, artNumber, subdivisionType, subNormalized);

        return new Law(normalizedKey)
        {
            Source = source,
            InstrumentNumber = inst,
            Article = artNumber,
            SubdivisionType = subdivisionType,
            SubdivisionValue = displaySubVal,                 // usar display padronizado
            NormalizedSubdivisionValue = subNormalized,
            FullCanonical = canonical
        };
    }

    /// <summary>
    /// Fábrica reduzida (somente instrumento).
    /// </summary>
    public static Law Create(LawSource source, string instrumentNumber)
        => Create(source, instrumentNumber, null, null, null);
    #endregion

    #region Properties
    public LawSource Source { get; init; }
    public string InstrumentNumber { get; init; } = string.Empty;
    public int? Article { get; init; }
    public LawSubdivisionType? SubdivisionType { get; init; }
    public string? SubdivisionValue { get; init; }
    public string? NormalizedSubdivisionValue { get; init; }
    public string FullCanonical { get; init; } = string.Empty;
    // NormalizedKey já exposto pelo parâmetro primário do record
    #endregion

    #region Public Methods
    /// <summary>
    /// Retorna nova instância com possíveis alterações. Null mantém o valor atual.
    /// Se o tipo de subdivisão mudar e nenhum novo valor for fornecido, o valor é descartado.
    /// </summary>
    public Law Update(
        LawSource? source = null,
        string? instrumentNumber = null,
        string? article = null,
        LawSubdivisionType? subdivisionType = null,
        string? subdivisionValue = null)
    {
        var newSource = source ?? Source;
        var newInstrument = instrumentNumber is null ? InstrumentNumber : Norm(instrumentNumber);
        var articleParam = article ?? Article?.ToString();
        var finalSubType = subdivisionType ?? SubdivisionType;

        string? finalSubValue;
        if (subdivisionType is not null && subdivisionType != SubdivisionType)
            finalSubValue = subdivisionValue; // reset se não informado
        else
            finalSubValue = subdivisionValue ?? SubdivisionValue;

        // Reconstruir
        var updated = Create(
            newSource,
            newInstrument,
            articleParam,
            finalSubType,
            finalSubValue
        );

        // Se NormalizedKey igual, retornar instância atual
        return updated.NormalizedKey == NormalizedKey ? this : updated;
    }
    #endregion

    #region Helpers (Canonical / Normalization)
    private static string BuildCanonical(
        LawSource source,
        string instrument,
        int? article,
        LawSubdivisionType? subType,
        string? subValue)
    {
        var parts = new List<string> { $"{source}:{instrument}" };
        if (article.HasValue)
            parts.Add($"Art.{article.Value}");
        if (subType.HasValue)
        {
            if (subType == LawSubdivisionType.CAPUT)
                parts.Add("caput");
            else if (!string.IsNullOrWhiteSpace(subValue))
                parts.Add($"{GetSubdivisionMarker(subType.Value)}{subValue}");
        }
        return string.Join(' ', parts);
    }

    private static string BuildNormalizedKey(
        LawSource source,
        string instrument,
        int? article,
        LawSubdivisionType? subType,
        string? normalizedSubVal)
        => string.Join('|', new[]
        {
            source.ToString().ToUpperInvariant(),
            instrument.ToUpperInvariant(),
            $"A:{(article.HasValue ? article.Value.ToString(CultureInfo.InvariantCulture) : "-")}",
            $"T:{(subType.HasValue ? ((int)subType.Value).ToString(CultureInfo.InvariantCulture) : "-")}",
            $"V:{(normalizedSubVal ?? "-")}"
        });

    private static string GetSubdivisionMarker(LawSubdivisionType type) => type switch
    {
        LawSubdivisionType.PARAGRAFO => "§",
        LawSubdivisionType.INCISO => "inc.",
        LawSubdivisionType.ALINEA => "al.",
        LawSubdivisionType.ITEM => "item ",
        LawSubdivisionType.CAPUT => "caput",
        _ => string.Empty
    };

    private static string? NormalizeSubdivisionValue(LawSubdivisionType? type, string? value)
    {
        if (type is null || type == LawSubdivisionType.CAPUT || string.IsNullOrWhiteSpace(value))
            return null;

        var raw = RemoveDiacritics(value.Trim()).ToUpperInvariant();

        return type switch
        {
            LawSubdivisionType.PARAGRAFO => raw is "UNICO" or "ÚNICO"
                ? "UNICO"
                : ExtractDigits(raw),
            LawSubdivisionType.INCISO => NormalizeInciso(raw),
            LawSubdivisionType.ALINEA => NormalizeLetra(raw),
            LawSubdivisionType.ITEM => ExtractDigits(raw),
            _ => raw
        };

        static string? ExtractDigits(string s)
        {
            var digits = new string(s.Where(char.IsDigit).ToArray());
            return string.IsNullOrEmpty(digits) ? null : digits;
        }

        static string? NormalizeInciso(string s)
        {
            var roman = new string(s.Where(c => c is >= 'A' and <= 'Z').ToArray());
            var intVal = RomanToInt(roman);
            return intVal.HasValue ? intVal.Value.ToString(CultureInfo.InvariantCulture) : roman;
        }

        static string? NormalizeLetra(string s)
        {
            var letter = s.FirstOrDefault(char.IsLetter);
            return letter == default ? null : letter.ToString();
        }
    }

    private static int? RomanToInt(string roman)
    {
        if (string.IsNullOrWhiteSpace(roman)) return null;
        var map = new Dictionary<char, int>
        {
            ['I'] = 1, ['V'] = 5, ['X'] = 10, ['L'] = 50,
            ['C'] = 100, ['D'] = 500, ['M'] = 1000
        };
        int total = 0;
        int prev = 0;
        for (int i = roman.Length - 1; i >= 0; i--)
        {
            if (!map.TryGetValue(roman[i], out var val)) return null;
            if (val < prev) total -= val; else { total += val; prev = val; }
        }
        return total > 0 ? total : null;
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(capacity: normalized.Length);
        foreach (var c in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static int? ParseNullableInt(string? s)
        => int.TryParse(s, out var v) ? v : null;

    private static string Norm(string v) => v.Trim();
    private static string? NormOrNull(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
    

    // NOVO helper: padroniza forma de exibição (não afeta NormalizedSubdivisionValue que já trata semântica)
    private static string? GetDisplaySubdivisionValue(LawSubdivisionType? type, string? raw)
    {
        if (type is null || string.IsNullOrWhiteSpace(raw)) return raw;
        return type switch
        {
            LawSubdivisionType.INCISO => raw.ToUpperInvariant(),   // Romanos / letras em maiúsculo
            LawSubdivisionType.ALINEA => raw.ToLowerInvariant(),   // Alíneas normalmente exibidas minúsculas
            _ => raw
        };
    }
    #endregion
}
