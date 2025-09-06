using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Contracts_IRepository = FocaAi.Application.StudyContext.Deck.GetNextQuestionBySubject.Contracts.IRepository;
// Certifique-se de que o namespace da interface está correto
using IRepository = FocaAi.Application.StudyContext.Deck.GetNextQuestionBySubject.Contracts.IRepository;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

/// <summary>
/// Implementação do repositório para o caso de uso de obtenção da próxima questão para estudo.
/// </summary>
public class Repository(AppDbContext context) : Contracts_IRepository
{
    /// <inheritdoc />
    public async Task<List<Guid>> GetQuestionIdsBySubjectAsync(LawSubject subject, CancellationToken cancellationToken)
    {
        return await context.Questions
            .AsNoTracking()
            .Where(q => q.SubjectsId == subject)
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<UserQuestionProgress?> GetMostOverdueReviewAsync(Guid userId, List<Guid> questionIds, CancellationToken cancellationToken)
    {
        // Lista vazia -> nada a retornar
        if (questionIds.Count == 0)
            return null;

        // Nova lógica: "overdue" = questão já vista (já tem registro) ordenada pela resposta mais antiga.
        // Usamos o owned type Stats para permitir tradução SQL (Stats.LastAnswerAtUtc).
        return await context.UserQuestionProgresses
            .AsNoTracking()
            .Where(p => p.UserId == userId &&
                        questionIds.Contains(p.QuestionId) &&
                        p.Stats.LastAnswerAtUtc != null)
            .OrderBy(p => p.Stats.LastAnswerAtUtc) // mais antiga primeiro
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Question?> GetFirstNewQuestionAsync(Guid userId, List<Guid> questionIds, CancellationToken cancellationToken)
    {
         // Se a lista de Ids for vazia, não há o que buscar.
        if (questionIds.Count == 0)
            return null;

        // Esta consulta busca por questões na lista de candidatas (questionIds)
        // para as quais NÃO EXISTE um registro de progresso para o usuário atual.
        // EF Core é inteligente o suficiente para traduzir isso em uma consulta SQL eficiente (geralmente com NOT EXISTS).
        return await context.Questions
            .AsNoTracking()
            .Where(q => questionIds.Contains(q.Id) &&
                        !context.UserQuestionProgresses.Any(p => p.UserId == userId && p.QuestionId == q.Id))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Question?> GetQuestionByIdAsync(Guid questionId, CancellationToken cancellationToken)
    {
        return await context.Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken);
    }
    
    public async Task CreateInitialProgressAsync(ExtendIdentityUser user, Question question, CancellationToken cancellationToken)
    {
        var newProgress = new UserQuestionProgress(user, question);
        await context.UserQuestionProgresses.AddAsync(newProgress, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await context.Users.FindAsync(new object[] { userId }, cancellationToken: cancellationToken);
    }
}