using FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1) Carrega o FlashCard
        Domain.StudyContext.Entities.FlashCard? card;
        try
        {
            card = await repository.GetByIdAsync(request.Id, cancellationToken);
            if (card is null)
            {
                var notFound = new Response("FlashCard não encontrado", 404);
                notFound.SetError("NOT_FOUND");
                return notFound;
            }
        }
        catch
        {
            var loadError = new Response("Falha ao carregar FlashCard", 500);
            loadError.SetError("LOAD_ERROR");
            return loadError;
        }

        // 2) Deleta
        try
        {
            await repository.DeleteAsync(card, cancellationToken);
        }
        catch
        {
            var delError = new Response("Falha ao deletar FlashCard", 500);
            delError.Id = card.Id;
            delError.SubjectsId = card.SubjectsId.HasValue ? (int)card.SubjectsId.Value : null;
            delError.SetError("DELETE_ERROR");
            return delError;
        }

        return new Response("FlashCard deletado")
        {
            Id = card.Id,
            SubjectsId = card.SubjectsId.HasValue ? (int)card.SubjectsId.Value : null
        };
    }
}