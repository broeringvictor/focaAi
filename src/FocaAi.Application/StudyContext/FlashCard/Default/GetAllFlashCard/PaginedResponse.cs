using FocaAi.Application.SharedContext;
using FocaAi.Application.SharedContext.Responses;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetAllFlashCard;

// A classe base PagedResponse é referenciada
public class PaginedResponse : PagedResponse<List<ResponseData>>
{
    public PaginedResponse(
        List<ResponseData>? data,
        int totalCount,
        int currentPage,
        int pageSize,
        string message = "",
        int statusCode = 200)
        : base(data, totalCount, currentPage, pageSize, message, statusCode)
    {
    }


    public PaginedResponse(string message, int statusCode = 400)
        : base(null, 0, 1, 1, message, statusCode)
    {
    }
}