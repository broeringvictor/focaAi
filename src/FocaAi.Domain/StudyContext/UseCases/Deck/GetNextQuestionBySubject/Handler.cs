using FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. Obter todas as questões candidatas para o assunto selecionado.
        var candidateQuestionIds = await repository.GetQuestionIdsBySubjectAsync(request.Subject, cancellationToken);
        if (candidateQuestionIds.Count == 0)
        {
            return new Response("Nenhuma questão encontrada para este assunto.", 404);
        }

        // --- Lógica de Curadoria ---

        // Prioridade 1: Buscar a revisão mais vencida.
        var overdueReview = await repository.GetMostOverdueReviewAsync(request.UserId, candidateQuestionIds, cancellationToken);
        if (overdueReview is not null)
        {
            var questionToReview = await repository.GetQuestionByIdAsync(overdueReview.QuestionId, cancellationToken);
            if(questionToReview is null) // Verificação de consistência
                return new Response("Erro ao carregar questão de revisão.", 500);

            var dto = new NextQuestionDto(questionToReview);
            return new Response("Questão de revisão encontrada.", dto);
        }

        var newQuestion = await repository.GetFirstNewQuestionAsync(request.UserId, candidateQuestionIds, cancellationToken);
        if (newQuestion is not null)
            {

                var user = await repository.GetUserByIdAsync(request.UserId, cancellationToken);
                if (user is null)
                    return new Response("Usuário da requisição não encontrado.", 404);

                // Criamos o registro de progresso inicial no banco de dados AGORA.
                await repository.CreateInitialProgressAsync(user, newQuestion, cancellationToken);
                // ---------------------------------

                var dto = new NextQuestionDto(newQuestion);
                return new Response("Nova questão encontrada.", dto);
            }

        // Se não há revisões vencidas nem questões novas, o usuário está em dia.
        return new Response("Você está em dia com esta matéria! Nenhuma questão para revisar agora.");
    }
    
}