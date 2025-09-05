using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
///     Junção entre Question e Law com metadados da menção.
/// </summary>
public class QuestionCitation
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