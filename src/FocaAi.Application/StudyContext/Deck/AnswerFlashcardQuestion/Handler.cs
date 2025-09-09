using FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion.Contracts;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.SharedContext.Abstractions;
using MediatR;

namespace FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion;

public sealed class Handler(IRepository repository, IDateTimeProvider dateTimeProvider) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        // Validate answer index
        if (command.AnswerIndex is < 0 or > 3)
            return new Response("AnswerIndex deve ser 0,1,2 ou 3", 400);

        // Validate quality level if provided (only 0,1,2 allowed: 0=Hard,1=Good,2=Easy)
        if (command.QualityLevel.HasValue && command.QualityLevel is < 0 or > 2)
            return new Response("QualityLevel deve ser 0 (Hard), 1 (Good) ou 2 (Easy)", 400);

        var flashcard = await repository.GetFlashcardWithQuestionsAsync(command.FlashcardId, cancellationToken);
        if (flashcard is null)
            return new Response("Flashcard não encontrado", 404);

        var question = flashcard.Questions.FirstOrDefault(q => q.Id == command.QuestionId);
        if (question is null)
            return new Response("Questão não pertence a este flashcard", 400);

        var cardProgress = await repository.GetUserFlashcardProgressForUpdateAsync(command.UserId, flashcard.Id, cancellationToken);
        if (cardProgress is null)
        {
            var userForCard = await repository.GetUserAsync(command.UserId, cancellationToken);
            if (userForCard is null)
                return new Response("Usuário não encontrado", 404);
            await repository.CreateInitialProgressAsync(userForCard, flashcard, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            cardProgress = await repository.GetUserFlashcardProgressForUpdateAsync(command.UserId, flashcard.Id, cancellationToken);
            if (cardProgress is null)
                return new Response("Falha ao criar progresso do flashcard", 500);
        }

        // Question progress handling
        var questionProgress = await repository.GetUserQuestionProgressForUpdateAsync(command.UserId, question.Id, cancellationToken);
        if (questionProgress is null)
        {
            var userForQuestion = await repository.GetUserAsync(command.UserId, cancellationToken);
            if (userForQuestion is null)
                return new Response("Usuário não encontrado", 404);
            await repository.CreateInitialQuestionProgressAsync(userForQuestion, question, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            questionProgress = await repository.GetUserQuestionProgressForUpdateAsync(command.UserId, question.Id, cancellationToken);
            if (questionProgress is null)
                return new Response("Falha ao criar progresso da questão", 500);
        }

        var userAlt = (CorrectAlternative)command.AnswerIndex;
        var isCorrect = question.CorrectAnswer == userAlt;

        // Update per-question stats (streaks, attempts)
        questionProgress.RegisterAnswer(isCorrect, dateTimeProvider);

        // Determine flashcard quality impact
        AnswerQuality quality = !isCorrect
            ? AnswerQuality.Again
            : command.QualityLevel switch
            {
                0 => AnswerQuality.Hard,
                2 => AnswerQuality.Easy,
                _ => AnswerQuality.Good
            };

        var reviewResult = Sm2Algorithm.CalculateNextReview(cardProgress.Progress, quality, dateTimeProvider);
        cardProgress.UpdateProgress(reviewResult);

        await repository.SaveChangesAsync(cancellationToken);

        var correctIndex = (int)question.CorrectAnswer;
        var correctLetter = question.CorrectAnswer switch
        {
            CorrectAlternative.A => "A",
            CorrectAlternative.B => "B",
            CorrectAlternative.C => "C",
            CorrectAlternative.D => "D",
            _ => "?"
        };

        return new Response(
            isCorrect ? "Resposta correta" : "Resposta incorreta",
            isCorrect,
            correctLetter,
            correctIndex,
            cardProgress.Progress.NextReviewDate,
            cardProgress.Progress.CardStatus.ToString());
    }
}
