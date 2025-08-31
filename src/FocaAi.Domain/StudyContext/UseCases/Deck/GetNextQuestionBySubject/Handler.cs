using FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

/// <summary>
/// Handler responsável por selecionar a próxima questão a ser apresentada ao usuário para estudo,
/// seguindo a lógica de curadoria:
///  - Prioriza revisões vencidas (overdue).
///  - Se não houver revisões vencidas, busca a primeira questão nova.
///  - Se não houver nada para revisar nem novas questões, retorna mensagem indicando que o usuário está em dia.
/// </summary>
/// <param name="repository">Repositório utilizado para acesso a dados (questões, progresso do usuário, revisões).</param>
public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    /// <summary>
    /// Processa a requisição para obter a próxima questão por assunto.
    /// A lógica segue:
    /// 1. Obtém IDs de questões candidatas para o assunto solicitado.
    /// 2. Verifica se existe revisão vencida; se existir, retorna essa questão para revisão.
    /// 3. Caso não haja revisão vencida, busca a primeira questão nova e cria o progresso inicial.
    /// 4. Se não houver itens para revisar nem novas questões, retorna resposta indicando que o usuário está em dia.
    /// </summary>
    /// <param name="request">Objeto que contém dados da requisição (UserId e Subject).</param>
    /// <param name="cancellationToken">Token para cancelamento da operação assíncrona.</param>
    /// <returns>
    /// Uma instância de <see cref="Response"/> contendo:
    /// - Status e mensagem adequada ao resultado da operação.
    /// - Em caso de sucesso (200), a propriedade Data preenchida com <see cref="ResponseData"/>.
    /// - Em caso de nenhum conteúdo (204) ou erro, a mensagem e status apropriados.
    /// </returns>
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

            var data = new ResponseData(
                questionToReview.Id,
                questionToReview.Statement,
                questionToReview.AlternativeA,
                questionToReview.AlternativeB,
                questionToReview.AlternativeC,
                questionToReview.AlternativeD
            );
            return new Response("Questão de revisão encontrada.", data);
        }

        var newQuestion = await repository.GetFirstNewQuestionAsync(request.UserId, candidateQuestionIds, cancellationToken);
        if (newQuestion is not null)
        {
            var user = await repository.GetUserByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                return new Response("Usuário da requisição não encontrado.", 404);

            // Criamos o registro de progresso inicial no banco de dados AGORA.
            await repository.CreateInitialProgressAsync(user, newQuestion, cancellationToken);
            

            var data = new ResponseData(
                newQuestion.Id,
                newQuestion.Statement,
                newQuestion.AlternativeA,
                newQuestion.AlternativeB,
                newQuestion.AlternativeC,
                newQuestion.AlternativeD
            );
            return new Response("Nova questão encontrada.", data);
        }

        // Se não há revisões vencidas nem questões novas, o usuário está em dia.
        return new Response("Você está em dia com esta matéria! Nenhuma questão para revisar agora.");
    }
    
}