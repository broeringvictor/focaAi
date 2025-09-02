using FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings.Contracts;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        bool? hasEmbedding;
        try
        {
            // 1. A chamada ao repositório agora retorna 'bool?' diretamente
            hasEmbedding = await repository.CheckIfEmbeddingsExistForUserAsync(command.Id, command.userId, cancellationToken);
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