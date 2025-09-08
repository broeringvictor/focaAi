using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;
// added for Subject VO

// added for IDateTimeProvider

namespace FocaAi.Domain.StudyContext.Entities.Questions;

/// <summary>
///     Representa uma questão de estudo, com seu enunciado, alternativas e a resposta correta.
/// </summary>
public class Question : Entity, IAggregateRoot
{
    /// <summary>
    ///     Construtor para uso do Entity Framework.
    /// </summary>
    protected Question() : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        // replaced individual alternative strings with value object
        AlternativeQuestions = AlternativeQuestions.CreateEmpty();
    }

    /// <summary>
    ///     Cria uma nova instância de uma Questão.
    /// </summary>
    /// <param name="statement">O enunciado da questão. Não pode ser nulo ou vazio.</param>
    /// <param name="alternativeA">O texto da alternativa A.</param>
    /// <param name="alternativeB">O texto da alternativa B.</param>
    /// <param name="alternativeC">O texto da alternativa C.</param>
    /// <param name="alternativeD">O texto da alternativa D.</param>
    /// <param name="correctAnswer">A alternativa correta.</param>
    public Question(
        string statement,
        string alternativeA,
        string alternativeB,
        string alternativeC,
        string alternativeD,
        CorrectAlternative correctAnswer,
        LawSubject? subject = null) : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        if (string.IsNullOrWhiteSpace(statement))
            throw new ArgumentException("O enunciado (statement) não pode ser nulo ou vazio.", nameof(statement));

        Statement = ValueObjects.Statement.Create(statement);
        AlternativeQuestions = AlternativeQuestions.Create(
            alternativeA,
            alternativeB,
            alternativeC,
            alternativeD,
            correctAnswer);
        Subject = subject.HasValue ? Subject.Create(subject.Value) : null;
    }

    [Required]
    public Statement Statement { get; private set; }
    
    /// <summary>
    /// Conjunto encapsulado das alternativas (A-D) e a alternativa correta como Value Object.
    /// Garante normalização (trim + colapso de espaços) e imutabilidade.
    /// </summary>
    public AlternativeQuestions AlternativeQuestions { get; private set; }

    /// <summary>Atalho somente leitura para o texto da alternativa A.</summary>
    public string AlternativeA => AlternativeQuestions.A;
    /// <summary>Atalho somente leitura para o texto da alternativa B.</summary>
    public string AlternativeB => AlternativeQuestions.B;
    /// <summary>Atalho somente leitura para o texto da alternativa C.</summary>
    public string AlternativeC => AlternativeQuestions.C;
    /// <summary>Atalho somente leitura para o texto da alternativa D.</summary>
    public string AlternativeD => AlternativeQuestions.D;
    /// <summary>Alternativa correta (enum) associada às alternativas atuais.</summary>
    public CorrectAlternative CorrectAnswer => AlternativeQuestions.CorrectAnswer;



    public ICollection<Flashcard> FlashCards { get; private set; } = new List<Flashcard>();



    public Exam? Exam { get; private set; }
    public int? ExamId { get; private set; }
    // Replaced Subjects entity + SubjectsId with Subject value object
    public Subject? Subject { get; private set; }
    public LawSubject? SubjectsId => Subject?.SubjectsId; // compatibility

    public byte[]? VectorEmbedding { get; private set; }

    // Snapshot agregado das citações (FullCanonical + trecho) para renderização rápida sem join pesado.
    public string? CitationsSnapshotJson { get; private set; }

    
    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } =
        new List<UserQuestionProgress>();

    /// <summary>
    ///     Define o embedding vetorial (float32 * 1536 -> 6144 bytes). Substitui qualquer valor anterior.
    /// </summary>
    /// <param name="bytes">Array de bytes já no formato float32 contiguous. Pode ser null para limpar.</param>
    public void SetEmbedding(byte[]? bytes)
    {
        VectorEmbedding = bytes;
    }

    public void SetCitationsSnapshotJson(string? json)
    {
        CitationsSnapshotJson = string.IsNullOrWhiteSpace(json) ? null : json.Trim();
    }

    public void SetSubject(LawSubject? lawSubject)
    {
        Subject = lawSubject.HasValue ? Subject.Create(lawSubject.Value) : null;
    }

    public void SetSubject(LawSubject? lawSubject, IDateTimeProvider provider)
    {
        Subject = lawSubject.HasValue ? Subject.Create(lawSubject.Value) : null;
        Tracker.Update(provider);
    }

    public void SetSubject(string? subjectCode)
    {
        Subject = string.IsNullOrWhiteSpace(subjectCode) ? null : Subject.Create(subjectCode!);
    }

    public void SetSubject(string? subjectCode, IDateTimeProvider provider)
    {
        Subject = string.IsNullOrWhiteSpace(subjectCode) ? null : Subject.Create(subjectCode!);
        Tracker.Update(provider);
    }

    public void SetSubject(Subject? subject)
    {
        Subject = subject;
    }

    public void SetSubject(Subject? subject, IDateTimeProvider provider)
    {
        Subject = subject;
        Tracker.Update(provider);
    }

    /// <summary>
    /// Atualiza as alternativas e a resposta correta recriando o Value Object (imutável) e
    /// registra a modificação no Tracker.
    /// </summary>
    /// <param name="alternativeA">Novo texto da alternativa A.</param>
    /// <param name="alternativeB">Novo texto da alternativa B.</param>
    /// <param name="alternativeC">Novo texto da alternativa C.</param>
    /// <param name="alternativeD">Novo texto da alternativa D.</param>
    /// <param name="correctAnswer">Nova alternativa correta.</param>
    /// <param name="provider">Provider para atualização de timestamps.</param>
    public void UpdateAlternatives(
        string alternativeA,
        string alternativeB,
        string alternativeC,
        string alternativeD,
        CorrectAlternative correctAnswer,
        IDateTimeProvider provider)
    {
        AlternativeQuestions = AlternativeQuestions.Update(
            alternativeA,
            alternativeB,
            alternativeC,
            alternativeD,
            correctAnswer);

        Tracker.Update(provider);
    }

    /// <summary>
    /// Verifica se a alternativa fornecida (enum) corresponde à correta.
    /// </summary>
    public bool IsCorrect(CorrectAlternative answer)
        => AlternativeQuestions.IsCorrect(answer);

    /// <summary>
    /// Verifica se a letra (A, B, C, D) fornecida corresponde à alternativa correta.
    /// Case-insensitive e ignora espaços.
    /// </summary>
    public bool IsCorrect(string answerLetter)
        => AlternativeQuestions.IsCorrect(answerLetter);
}