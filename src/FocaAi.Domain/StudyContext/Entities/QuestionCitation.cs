using FocaAi.Domain.SharedContext.Entities;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
///     Junção entre Question e LegalCitation com metadados da menção.
/// </summary>
public class QuestionCitation : Entity
{
    protected QuestionCitation()
    {
        /* EF */
    }

    public QuestionCitation(Guid questionId, Guid legalCitationId, MentionType mentionType, double confidence,
        string? snapshotText)
    {
        QuestionId = questionId;
        LegalCitationId = legalCitationId;
        MentionType = mentionType;
        Confidence = confidence;
        SnapshotText = string.IsNullOrWhiteSpace(snapshotText) ? null : snapshotText.Trim();
    }

    public Guid QuestionId { get; private set; }
    public Question Question { get; private set; } = null!;
    public Guid LegalCitationId { get; private set; }
    public LegalCitation LegalCitation { get; private set; } = null!;
    public MentionType MentionType { get; private set; }
    public double Confidence { get; private set; }
    public string? SnapshotText { get; private set; }
}

public enum MentionType
{
    Direct = 1,
    Indirect = 2,
    Jurisprudential = 3
}