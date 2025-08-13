using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

// A classe base PagedResponse é referenciada
public class PaginedResponse : SharedContext.UseCases.PagedResponse<List<ResponseData>>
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
    Enums.LawSubject? SubjectsId,
    List<Guid> QuestionIds, 
    string Statement,
    List<string> ImageUrls  
);