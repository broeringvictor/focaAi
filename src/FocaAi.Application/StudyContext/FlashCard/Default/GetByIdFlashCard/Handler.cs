using FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        Domain.StudyContext.Entities.FlashCard? card;
        try
        {
            card = await repository.GetByIdAsync(command.Id, command.userId, cancellationToken);
            if (card is null)
            {
                var resp = new Response("FlashCard não encontrado", 404);
                resp.SetError("NOT_FOUND");
                return resp;
            }
        }
        catch
        {
            var resp = new Response("Falha ao carregar FlashCard", 500);
            resp.SetError("LOAD_ERROR");
            return resp;
        }

        var data = new ResponseData(
            card.Id,
            card.userId,
            card.Title,
            card.SubjectsId,
            card.Questions.Select(q => q.Id).ToList(),
            card.Statement,
            card.Images.Select(i => i.Url).ToList(),
            card.CreatedAt,
            card.UpdatedAt,
            card.HasEmbedding,
            card.EmbeddingCreatedAt
        );

        return new Response("FlashCard carregado", data);
    }
}