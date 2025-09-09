using FocaAi.Application.StudyContext.Deck.GetNextFlashcard.Contracts;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard;

public sealed class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        Response BuildResponse(
            string message,
            Domain.StudyContext.Entities.Flashcards.Flashcard flashcard,
            bool isNew,
            DateTime? nextReviewDate,
            string cardStatus,
            string instruction)
        {
            var firstQuestion = flashcard.Questions.FirstOrDefault();
            var data = new ResponseData(
                FlashcardId: flashcard.Id,
                Title: flashcard.Title,
                Subject: flashcard.SubjectsId,
                NextReviewDate: nextReviewDate,
                CardStatus: cardStatus,
                IsNew: isNew,
                FirstQuestionId: firstQuestion?.Id,
                Instruction: instruction,
                FirstQuestionStatement: command.IncludeQuestion && firstQuestion is not null ? firstQuestion.Statement.Value : null,
                FirstQuestionAlternativeA: command.IncludeQuestion && firstQuestion is not null ? firstQuestion.AlternativeA : null,
                FirstQuestionAlternativeB: command.IncludeQuestion && firstQuestion is not null ? firstQuestion.AlternativeB : null,
                FirstQuestionAlternativeC: command.IncludeQuestion && firstQuestion is not null ? firstQuestion.AlternativeC : null,
                FirstQuestionAlternativeD: command.IncludeQuestion && firstQuestion is not null ? firstQuestion.AlternativeD : null
            );
            return new Response(message, data);
        }

        // 1. Due flashcard first (NextReviewDate <= today)
        var due = await repository.GetNextDueFlashcardAsync(command.userId, command.Subject, today, cancellationToken);
        if (due is not null)
        {
            var flashcard = await repository.GetFlashcardByIdWithQuestionsAsync(due.FlashCardId, cancellationToken);
            if (flashcard is null)
                return new Response("Flashcard inconsistente.", 500);
            return BuildResponse(
                message: "Flashcard para revisão.",
                flashcard: flashcard,
                isNew: false,
                nextReviewDate: due.Progress.NextReviewDate,
                cardStatus: due.Progress.CardStatus.ToString(),
                instruction: $"Estude este flashcard. Para ver detalhes: GET /api/v1/study/flashcards/{flashcard.Id}");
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
            return BuildResponse(
                message: "Novo flashcard disponível.",
                flashcard: newFlashcard,
                isNew: true,
                nextReviewDate: null,
                cardStatus: "New",
                instruction: $"Flashcard novo. Para começar: GET /api/v1/study/flashcards/{newFlashcard.Id}");
        }
        // 3. Earliest upcoming (user is ahead)
        var upcoming = await repository.GetEarliestUpcomingFlashcardAsync(command.userId, command.Subject, today, cancellationToken);
        if (upcoming is not null)
        {
            var flashcard = await repository.GetFlashcardByIdWithQuestionsAsync(upcoming.FlashCardId, cancellationToken);
            if (flashcard is null)
                return new Response("Flashcard inconsistente.", 500);
            return BuildResponse(
                message: "Nenhum flashcard devido agora. Próximo agendado.",
                flashcard: flashcard,
                isNew: false,
                nextReviewDate: upcoming.Progress.NextReviewDate,
                cardStatus: upcoming.Progress.CardStatus.ToString(),
                instruction: $"Você está adiantado. Próxima revisão em {upcoming.Progress.NextReviewDate:yyyy-MM-dd}. Veja detalhes em GET /api/v1/study/flashcards/{flashcard.Id}");
        }
        return new Response("Nenhum flashcard disponível no momento."); // 204
    }
}
