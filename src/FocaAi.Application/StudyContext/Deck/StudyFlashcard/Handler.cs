using FocaAi.Application.StudyContext.Deck.StudyFlashcard.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using MediatR;

namespace FocaAi.Application.StudyContext.Deck.StudyFlashcard;

/// <summary>
/// Handler responsável por iniciar/continuar o estudo de um flashcard.
/// 1. Carrega o flashcard (com questões).
/// 2. Garante existência de progresso do usuário para o flashcard (cria se não existir).
/// 3. Seleciona uma questão do flashcard (primeira disponível no momento / simples).
/// 4. Retorna instrução de como recuperar o flashcard completo pelo Id.
/// </summary>
public sealed class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. Carregar flashcard com questões
        var flashcard = await repository.GetFlashcardWithQuestionsAsync(request.flashcardId, cancellationToken);
        if (flashcard is null)
            return new Response("Flashcard não encontrado.", 404);

        if (flashcard.Questions is null || flashcard.Questions.Count == 0)
            return new Response("Este flashcard ainda não possui questões associadas.", 404);

        // 2. Garantir progresso do usuário
        var progress = await repository.GetUserFlashcardProgressAsync(request.userId, flashcard.Id, cancellationToken);
        if (progress is null)
        {
            var user = await repository.GetUserByIdAsync(request.userId, cancellationToken);
            if (user is null)
                return new Response("Usuário não encontrado.", 404);

            await repository.CreateInitialFlashcardProgressAsync(user, flashcard, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            progress = await repository.GetUserFlashcardProgressAsync(request.userId, flashcard.Id, cancellationToken);
        }

        if (progress is null)
            return new Response("Falha ao criar progresso para o flashcard.", 500);

        // 3. Selecionar questão (estratégia simples: primeira). Poderia evoluir para randomização ou spaced repetition por questão.
        var question = flashcard.Questions.First();

        // 4. Montar resposta com instrução para recuperar o flashcard completo
        var instruction = $"Recupere o flashcard completo via GET /flashcards/{flashcard.Id}";

        var data = new ResponseData(
            FlashcardId: flashcard.Id,
            QuestionId: question.Id,
            Statement: question.Statement.Value,
            AlternativeA: question.AlternativeA,
            AlternativeB: question.AlternativeB,
            AlternativeC: question.AlternativeC,
            AlternativeD: question.AlternativeD,
            NextReviewDate: progress.NextReviewDate,
            Instruction: instruction
        );

        return new Response("Flashcard pronto para estudo.", data);
    }
}
