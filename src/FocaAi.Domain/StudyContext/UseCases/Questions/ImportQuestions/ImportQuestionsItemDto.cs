using FocaAi.Domain.StudyContext.Enums;
using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions;

/// <summary>
/// Item de importação de questão (linha do JSON).
/// </summary>
public sealed class ImportQuestionsItemDto
{
    [Required]
    public string Statement { get; set; } = string.Empty;
    [Required]
    public string AlternativeA { get; set; } = string.Empty;
    public string AlternativeB { get; set; } = string.Empty;
    public string AlternativeC { get; set; } = string.Empty;
    public string AlternativeD { get; set; } = string.Empty;
    [Required]
    public string CorrectAnswer { get; set; } = string.Empty; // A|B|C|D
    public int? ExamId { get; set; }
    public LawSubject? SubjectsId { get; set; }
    public int? TopicClusterId { get; set; }
    public string? ExamName { get; set; }
}
