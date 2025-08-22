using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetByIdFlashCard;

public sealed class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    public ResponseData? Data { get; set; }
}

public sealed record ResponseData(
    Guid Id,
    long UserId,
    string? Title,
    LawSubject? SubjectsId,
    List<Guid> QuestionIds,
    string Statement,
    List<string> ImageUrls,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);