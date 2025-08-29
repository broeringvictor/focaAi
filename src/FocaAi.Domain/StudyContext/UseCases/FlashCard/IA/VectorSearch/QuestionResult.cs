namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.VectorSearch;

/// <summary>
///     Item de resultado contendo a questão e seu score de similaridade com o FlashCard.
/// </summary>
/// <param name="Id">Id da questão.</param>
/// <param name="Statement">Enunciado da questão.</param>
/// <param name="Score">Score de similaridade (cosseno).</param>
public record QuestionResult(Guid Id, string Statement, float Score);