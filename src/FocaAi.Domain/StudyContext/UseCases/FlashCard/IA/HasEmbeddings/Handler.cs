using FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        bool? hasEmbedding;
        try
        {
            // 1. A chamada ao repositório agora retorna 'bool?' diretamente
            hasEmbedding = await repository.CheckIfEmbeddingsExistForUserAsync(request.Id, request.UserId, cancellationToken);
        }
        catch
        {
            var resp = new Response("Falha ao consultar o FlashCard", 500);
            resp.SetError("QUERY_ERROR");
            return resp;
        }


        var data = new ResponseData(
            hasEmbedding.Value 
        );

        return new Response("Status do embedding verificado com sucesso", data);
    }
}