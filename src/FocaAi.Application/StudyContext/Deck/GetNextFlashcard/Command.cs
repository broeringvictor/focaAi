namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard;

using FocaAi.Domain.StudyContext.Enums;
using MediatR;

/// <summary>
/// Command para obter o próximo flashcard para estudo (por data de revisão) opcionalmente filtrado por assunto.
/// </summary>
/// <param name="userId">Id do usuário autenticado.</param>
/// <param name="Subject">Filtro opcional por área do direito.</param>
/// <param name="IncludeQuestion">Se true, inclui dados completos da primeira questão.</param>
public sealed record Command(Guid userId, LawSubject? Subject, bool IncludeQuestion) : IRequest<Response>;
