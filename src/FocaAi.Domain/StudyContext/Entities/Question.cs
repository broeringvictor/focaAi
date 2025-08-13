using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using System;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
/// Representa uma questão de estudo, com seu enunciado, alternativas e a resposta correta.
/// </summary>
public class Question : Entity
{
    /// <summary>
    /// Construtor para uso do Entity Framework.
    /// </summary>
    protected Question()
    {
        // --- MELHORIA: Inicializando propriedades para evitar estado nulo ---
        Statement = string.Empty;
        AlternativeA = string.Empty;
        AlternativeB = string.Empty;
        AlternativeC = string.Empty;
        AlternativeD = string.Empty;
        // CorrectAnswer, como é um enum (struct), já tem um valor padrão (0), que seria 'A'.
    }

    /// <summary>
    /// Cria uma nova instância de uma Questão.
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
        CorrectAlternative correctAnswer)
    {
        // Validações para garantir a consistência da entidade (Guard Clauses) ---
        if (string.IsNullOrWhiteSpace(statement))
            throw new ArgumentException("O enunciado (statement) não pode ser nulo ou vazio.", nameof(statement));
        
        if (string.IsNullOrWhiteSpace(alternativeA))
            throw new ArgumentException("A alternativa A não pode ser nula ou vazia.", nameof(alternativeA));
            
        if (string.IsNullOrWhiteSpace(alternativeB))
            throw new ArgumentException("A alternativa B não pode ser nula ou vazia.", nameof(alternativeB));

        if (string.IsNullOrWhiteSpace(alternativeC))
            throw new ArgumentException("A alternativa C não pode ser nula ou vazia.", nameof(alternativeC));
            
        if (string.IsNullOrWhiteSpace(alternativeD))
            throw new ArgumentException("A alternativa D não pode ser nula ou vazia.", nameof(alternativeD));

        Statement = statement;
        AlternativeA = alternativeA;
        AlternativeB = alternativeB;
        AlternativeC = alternativeC;
        AlternativeD = alternativeD;
        CorrectAnswer = correctAnswer;
    }
    
    public string Statement { get; private set; }
    public string AlternativeA { get; private set; }
    public string AlternativeB { get; private set; }
    public string AlternativeC { get; private set; }
    public string AlternativeD { get; private set; }
    public CorrectAlternative CorrectAnswer { get; private set; }
    public TopicCluster? TopicCluster { get; private set; }
    public int? TopicClusterId { get; private set; }
    
    public ICollection<FlashCard> FlashCards { get; private set; } = new List<FlashCard>();
    


    // Navegação para prova (Exam) - Exam.Id agora é int
    public Exam? Exam { get; private set; }
    public int? ExamId { get; private set; }
    public Subjects? Subjects { get; private set; }
    public LawSubject? SubjectsId { get; private set; }
    
    public byte[]? VectorEmbedding { get; private set; }
    
    // Snapshot agregado das citações (FullCanonical + trecho) para renderização rápida sem join pesado.
    public string? CitationsSnapshotJson { get; private set; }

    public ICollection<QuestionCitation> QuestionCitations { get; private set; } = new List<QuestionCitation>();
    
    /// <summary>
    /// Define o embedding vetorial (float32 * 1536 -> 6144 bytes). Substitui qualquer valor anterior.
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
    
    public ICollection<UserQuestionProgress> UserQuestionProgresses { get; private set; } = new List<UserQuestionProgress>();
}