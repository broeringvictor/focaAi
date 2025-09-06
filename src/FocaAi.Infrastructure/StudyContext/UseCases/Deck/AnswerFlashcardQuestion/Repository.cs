using FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Deck.AnswerFlashcardQuestion;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Flashcard?> GetFlashcardWithQuestionsAsync(Guid flashcardId, CancellationToken ct)
        => await context.FlashCards.Include(f => f.Questions).FirstOrDefaultAsync(f => f.Id == flashcardId, ct);

    public async Task<Question?> GetQuestionByIdAsync(Guid questionId, CancellationToken ct)
        => await context.Questions.FirstOrDefaultAsync(q => q.Id == questionId, ct);

    public async Task<UserFlashCardProgress?> GetUserFlashcardProgressAsync(Guid userId, Guid flashcardId, CancellationToken ct)
        => await context.UserFlashCardProgresses.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == userId && p.FlashCardId == flashcardId, ct);

    public async Task<UserFlashCardProgress?> GetUserFlashcardProgressForUpdateAsync(Guid userId, Guid flashcardId, CancellationToken ct)
        => await context.UserFlashCardProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.FlashCardId == flashcardId, ct);

    public async Task<UserQuestionProgress?> GetUserQuestionProgressForUpdateAsync(Guid userId, Guid questionId, CancellationToken ct)
        => await context.UserQuestionProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.QuestionId == questionId, ct);

    public async Task CreateInitialQuestionProgressAsync(ExtendIdentityUser user, Question question, CancellationToken ct)
    {
        var qp = new UserQuestionProgress(user, question);
        await context.UserQuestionProgresses.AddAsync(qp, ct);
    }

    public async Task<ExtendIdentityUser?> GetUserAsync(Guid userId, CancellationToken ct)
        => await context.Users.FindAsync(new object[] { userId }, cancellationToken: ct);

    public async Task CreateInitialProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken ct)
    {
        var progress = new UserFlashCardProgress(user, flashcard);
        await context.UserFlashCardProgresses.AddAsync(progress, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct) => await context.SaveChangesAsync(ct);
}
