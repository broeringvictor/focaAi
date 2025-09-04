using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.Deck.GetNextQuestionBySubject.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Question>
{
    /// <summary>
    /// Obtém os IDs de todas as questões associadas a um determinado assunto (LawSubject).
    /// </summary>
    Task<List<Guid>> GetQuestionIdsBySubjectAsync(LawSubject subject, CancellationToken cancellationToken);

    /// <summary>
    /// Encontra o progresso de revisão mais antigo (vencido) para um usuário
    /// dentro de um conjunto específico de questões.
    /// </summary>
    Task<UserQuestionProgress?> GetMostOverdueReviewAsync(Guid userId, List<Guid> questionIds, CancellationToken cancellationToken);

    /// <summary>
    /// Encontra a primeira questão "nova" (nunca estudada pelo usuário)
    /// dentro de um conjunto específico de questões.
    /// </summary>
    Task<Question?> GetFirstNewQuestionAsync(Guid userId, List<Guid> questionIds, CancellationToken cancellationToken);
    
    /// <summary>
    /// Obtém uma entidade de Questão completa pelo seu ID.
    /// </summary>
    Task<Question?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken);
    
    /// <summary>
    /// Cria o registro de progresso inicial para um usuário e uma nova questão.
    /// </summary>
    Task CreateInitialProgressAsync(ExtendIdentityUser user, Question question, CancellationToken cancellationToken);
    
    // Adicione também um método para buscar o usuário, que será necessário.
    Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
}