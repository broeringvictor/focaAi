using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.Deck.StudyFlashcard;

/// <summary>
/// Dados retornados ao estudar um flashcard: inclui uma questão associada e metadados mínimos.
/// </summary>
public sealed record ResponseData(
    Guid FlashcardId,
    Guid QuestionId,
    string Statement,
    string AlternativeA,
    string AlternativeB,
    string AlternativeC,
    string AlternativeD,
    DateTime NextReviewDate,
    string Instruction // instrução para recuperar o flashcard completo
);
