namespace FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion;

using MediatR;

/// <summary>
/// Request to answer a flashcard question.
/// AnswerIndex: 0=A,1=B,2=C,3=D.
/// QualityLevel (optional, only applied if answer is correct): 0=Hard,1=Good,2=Easy.
/// If incorrect, quality is forced to Again.
/// </summary>
public sealed record Request(
    Guid UserId,
    Guid FlashcardId,
    Guid QuestionId,
    int AnswerIndex,
    int? QualityLevel) : IRequest<Response>;
