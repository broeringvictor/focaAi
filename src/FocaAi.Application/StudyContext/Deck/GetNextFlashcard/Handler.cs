using FocaAi.Application.StudyContext.Deck.GetNextFlashcard.Contracts;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard;

public sealed class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        // 1. Due flashcard first (NextReviewDate <= today)
        var due = await repository.GetNextDueFlashcardAsync(command.userId, command.Subject, today, cancellationToken);
        if (due is not null)
        {
            var flashcard = await repository.GetFlashcardByIdWithQuestionsAsync(due.FlashCardId, cancellationToken);
            if (flashcard is null)
                return new Response("Flashcard inconsistente.", 500);
            var firstQuestion = flashcard.Questions.FirstOrDefault();
            var data = new ResponseData(
                FlashcardId: flashcard.Id,
                Title: flashcard.Title,
                Subject: flashcard.SubjectsId,
                NextReviewDate: due.NextReviewDate,
                CardStatus: due.CardStatus.ToString(),
                IsNew: false,
                FirstQuestionId: firstQuestion?.Id,
                Instruction: $"Estude este flashcard. Para ver detalhes: GET /api/v1/study/flashcards/{flashcard.Id}"
            );
            return new Response("Flashcard para revisão.", data);
        }
        // 2. New flashcard (no progress yet)
        var newFlashcard = await repository.GetFirstNewFlashcardAsync(command.userId, command.Subject, cancellationToken);
        if (newFlashcard is not null)
        {
            var user = await repository.GetUserAsync(command.userId, cancellationToken);
            if (user is null)
                return new Response("Usuário não encontrado.", 404);
            await repository.CreateInitialProgressAsync(user, newFlashcard, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            var firstQuestion = newFlashcard.Questions.FirstOrDefault();
            var data = new ResponseData(
                FlashcardId: newFlashcard.Id,
                Title: newFlashcard.Title,
                Subject: newFlashcard.SubjectsId,
                NextReviewDate: null,
                CardStatus: "New",
                IsNew: true,
                FirstQuestionId: firstQuestion?.Id,
                Instruction: $"Flashcard novo. Para começar: GET /api/v1/study/flashcards/{newFlashcard.Id}"
            );
            return new Response("Novo flashcard disponível.", data);
        }
        // 3. Earliest upcoming (user is ahead)
        var upcoming = await repository.GetEarliestUpcomingFlashcardAsync(command.userId, command.Subject, today, cancellationToken);
        if (upcoming is not null)
        {
            var flashcard = await repository.GetFlashcardByIdWithQuestionsAsync(upcoming.FlashCardId, cancellationToken);
            if (flashcard is null)
                return new Response("Flashcard inconsistente.", 500);
            var firstQuestion = flashcard.Questions.FirstOrDefault();
            var data = new ResponseData(
                FlashcardId: flashcard.Id,
                Title: flashcard.Title,
                Subject: flashcard.SubjectsId,
                NextReviewDate: upcoming.NextReviewDate,
                CardStatus: upcoming.CardStatus.ToString(),
                IsNew: false,
                FirstQuestionId: firstQuestion?.Id,
                Instruction: $"Você está adiantado. Próxima revisão em {upcoming.NextReviewDate:yyyy-MM-dd}. Veja detalhes em GET /api/v1/study/flashcards/{flashcard.Id}"
            );
            return new Response("Nenhum flashcard devido agora. Próximo agendado.", data);
        }
        return new Response("Nenhum flashcard disponível no momento."); // 204
    }
}
