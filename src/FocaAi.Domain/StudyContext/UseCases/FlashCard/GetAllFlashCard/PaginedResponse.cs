using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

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

public record ResponseData(
    Guid Id,
    string? Title,
    LawSubject? SubjectsId,
    List<Guid> QuestionIds,
    string Statement,
    List<string> ImageUrls
);