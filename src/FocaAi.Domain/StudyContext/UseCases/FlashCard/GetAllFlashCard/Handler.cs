using FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, PaginedResponse>
{
    public async Task<PaginedResponse> Handle(Request request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = request.UserId;
            
            
            return await repository.GetAllFlashCardsAsync(
                userId,
                request.SubjectsId,
                request.PaginedRequest,
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            return new PaginedResponse("Falha ao consultar os FlashCards.", 500);
        }
    }
}