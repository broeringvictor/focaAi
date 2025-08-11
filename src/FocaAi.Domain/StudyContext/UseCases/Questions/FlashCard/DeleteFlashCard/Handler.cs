using FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1) Carrega o FlashCard
        StudyContext.Entities.FlashCard? card;
        try
        {
            card = await repository.GetByIdAsync(request.Id, cancellationToken);
            if (card is null)
                return new Response("FlashCard não encontrado", 404);
        }
        catch
        {
            return new Response("Falha ao carregar FlashCard", 500);
        }

        // 2) Deleta
        try
        {
            await repository.DeleteAsync(card, cancellationToken);
        }
        catch
        {
            return new Response("Falha ao deletar FlashCard", 500);
        }

        return new Response("FlashCard deletado");
    }
}
