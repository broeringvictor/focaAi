using FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetAllFlashCard.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetAllFlashCard;

public class Handler(IRepository repository) : IRequestHandler<Request, PaginedResponse>
{
    private static readonly HashSet<string> AllowedSort = new(StringComparer.OrdinalIgnoreCase)
        { "createdDesc", "createdAsc", "titleAsc", "titleDesc" };

    public async Task<PaginedResponse> Handle(Request request, CancellationToken cancellationToken)
    {
        try
        {
            if (!AllowedSort.Contains(request.Sort))
            {
                var resp = new PaginedResponse("Sort inválido");
                resp.SetError("INVALID_SORT");
                return resp;
            }

            var userId = request.userId;

            return await repository.GetAllFlashCardsAsync(
                userId,
                request.SubjectsId,
                request.PaginedRequest,
                request.Sort,
                request.IncludeStatement,
                cancellationToken
            );
        }
        catch (Exception)
        {
            var resp = new PaginedResponse("Falha ao consultar os FlashCards.", 500);
            resp.SetError("LIST_ERROR");
            return resp;
        }
    }
}