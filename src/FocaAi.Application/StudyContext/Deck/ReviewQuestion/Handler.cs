/*
using FocaAi.Domain.StudyContext.UseCases.Deck.ReviewQuestion;
using FocaAi.Domain.StudyContext.UseCases.Deck.ReviewQuestion.Contracts;
using FocaAi.Domain.StudyContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.ReviewQuestion;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. Buscar o progresso atual no banco
        var currentProgress = await repository.GetUserQuestionProgressAsync(request.userId, request.QuestionId, cancellationToken);
        if (currentProgress is null)
            return new Response("Progresso para esta questão não encontrado.", 404);

        // 2. Chamar o algoritmo estático para obter o novo estado
        var reviewResult = Sm2InspiredAlgorithm.CalculateNextReview(currentProgress, request.Quality);
        
        // 3. Pedir à entidade para atualizar seu próprio estado
        currentProgress.UpdateProgress(reviewResult);

        // 4. Salvar as mudanças
        await repository.SaveChangesAsync(cancellationToken);

        return new Response("Progresso atualizado com sucesso.", 204);
    }
}
*/

namespace FocaAi.Application.StudyContext.Deck.ReviewQuestion;