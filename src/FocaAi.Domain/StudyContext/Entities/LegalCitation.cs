using FocaAi.Domain.SharedContext.Entities;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
/// Representa uma citação legal (artigo de lei, súmula, etc.) normalizada e reutilizável.
/// </summary>
public class LegalCitation : Entity
{
    protected LegalCitation() { /* EF */ }

    public LegalCitation(
        string source,
        string instrumentNumber,
        string? article,
        string? subdivisionType,
        string? subdivisionValue,
        string fullCanonical,
        string? currentText)
    {
        Source = source.Trim();
        InstrumentNumber = instrumentNumber.Trim();
        Article = string.IsNullOrWhiteSpace(article) ? null : article.Trim();
        SubdivisionType = string.IsNullOrWhiteSpace(subdivisionType) ? null : subdivisionType.Trim();
        SubdivisionValue = string.IsNullOrWhiteSpace(subdivisionValue) ? null : subdivisionValue.Trim();
        FullCanonical = fullCanonical.Trim();
        CurrentText = string.IsNullOrWhiteSpace(currentText) ? null : currentText.Trim();
        Status = LegalCitationStatus.Active;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string Source { get; private set; } = null!;                 // Ex: CF, CTN, LEI, SUMULA_STF
    public string InstrumentNumber { get; private set; } = null!;       // Ex: CF/88, Lei 8.666/93
    public string? Article { get; private set; }                        // Ex: 37
    public string? SubdivisionType { get; private set; }                // Ex: §, inciso, alinea
    public string? SubdivisionValue { get; private set; }               // Ex: 6º, I, a
    public string FullCanonical { get; private set; } = null!;          // Ex: CF/88 Art.37 §6º
    public LegalCitationStatus Status { get; private set; }
    public string? CurrentText { get; private set; }                    // Texto vigente resumido
    public string? SynonymsJson { get; private set; }                   // Json de sinônimos/aliases
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }

    public void UpdateText(string? text)
    {
        CurrentText = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        Touch();
    }

    public void UpdateSynonyms(string? synonymsJson)
    {
        SynonymsJson = string.IsNullOrWhiteSpace(synonymsJson) ? null : synonymsJson.Trim();
        Touch();
    }

    public void SetStatus(LegalCitationStatus status)
    {
        Status = status;
        Touch();
    }

    public void SetEffectivePeriod(DateTime? from, DateTime? to)
    {
        EffectiveFrom = from;
        EffectiveTo = to;
        Touch();
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;

    public ICollection<QuestionCitation> QuestionCitations { get; private set; } = new List<QuestionCitation>();
}

public enum LegalCitationStatus
{
    Active = 1,
    Amended = 2,
    Revoked = 3
}
