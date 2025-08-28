
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.SaveQuestions.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.SaveQuestions;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<FocaAi.Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, long userId, CancellationToken cancellationToken)
    {
        return await context.FlashCards
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
    }




    public async Task AddFlashcardQuestionsAsync(Domain.StudyContext.Entities.FlashCard card, List<Guid> questionsList, CancellationToken cancellationToken)
    {
        // 1. Busca todas as questões em uma única query (isto está correto)
        var questionsToAdd = await context.Questions
            .Where(q => questionsList.Contains(q.Id))
            .ToListAsync(cancellationToken);

        // 2. CORREÇÃO: Itera sobre as questões e adiciona uma a uma
        foreach (var question in questionsToAdd)
        {
            // Adiciona apenas se a questão ainda não estiver na coleção
            if (!card.Questions.Any(q => q.Id == question.Id))
            {
                card.Questions.Add(question);
            }
        }
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        
    }
}


