namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard;

using FocaAi.Domain.StudyContext.Enums;
using MediatR;

/// <summary>
/// Request para obter o próximo flashcard para estudo (por data de revisão) opcionalmente filtrado por assunto.
/// </summary>
/// <param name="userId">Id do usuário autenticado.</param>
/// <param name="Subject">Filtro opcional por área do direito.</param>
public sealed record Request(Guid userId, LawSubject? Subject) : IRequest<Response>;
