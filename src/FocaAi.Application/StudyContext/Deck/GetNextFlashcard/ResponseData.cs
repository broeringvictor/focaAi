namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard;

using FocaAi.Domain.StudyContext.Enums;

public sealed record ResponseData(
    Guid FlashcardId,
    string? Title,
    LawSubject? Subject,
    DateTime? NextReviewDate,
    string CardStatus,
    bool IsNew,
    Guid? FirstQuestionId,
    string Instruction,
    // Campos opcionais da primeira questão
    string? FirstQuestionStatement,
    string? FirstQuestionAlternativeA,
    string? FirstQuestionAlternativeB,
    string? FirstQuestionAlternativeC,
    string? FirstQuestionAlternativeD
);
