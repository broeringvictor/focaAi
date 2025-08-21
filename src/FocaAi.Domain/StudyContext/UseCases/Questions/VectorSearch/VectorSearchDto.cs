using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

/// <summary>
///     DTO for vector search of similar questions.
/// </summary>
public class VectorSearchDto
{
    /// <summary>
    ///     Question ID to find similar questions for.
    /// </summary>
    [Required(ErrorMessage = "O Id da pergunta é obrigatório.")]
    public Guid? QuestionId { get; set; }

    /// <summary>
    ///     Number of top similar questions to return.
    /// </summary>
    [Range(1, 100, ErrorMessage = "TopK deve estar entre 1 e 100.")]
    public int TopK { get; set; } = 5;

    /// <summary>
    ///     Texto livre para busca semântica/lexical caso não se use QuestionId.
    /// </summary>
    public string? Query { get; set; }

    /// <summary>
    ///     Filtro por área/SubjectsId (opcional).
    /// </summary>
    public LawSubject? SubjectsId { get; set; }

    /// <summary>
    ///     Se verdadeiro exige que todos os termos apareçam no enunciado para ser candidato textual.
    /// </summary>
    public bool MatchAllTerms { get; set; } = false;
}