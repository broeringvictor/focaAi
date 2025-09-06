namespace FocaAi.Application.StudyContext.Deck.StudyFlashcard;

using MediatR;

/// <summary>
/// Request para iniciar/continuar estudo de um flashcard específico.
/// </summary>
/// <param name="userId">Id do usuário autenticado.</param>
/// <param name="flashcardId">Id do flashcard a ser estudado.</param>
public sealed record Request(Guid userId, Guid flashcardId) : IRequest<Response>;
