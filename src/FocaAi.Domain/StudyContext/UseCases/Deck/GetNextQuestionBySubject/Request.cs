using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

/// <summary>
/// Representa a requisição para obter a próxima questão de estudo
/// baseada em uma área do direito específica.
/// </summary>
/// <param name="UserId">ID do usuário autenticado.</param>
/// <param name="Subject">A área do direito (assunto) para a sessão de estudo.</param>
public record Request(long UserId, LawSubject Subject) : IRequest<Response>;