using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Response : SharedContext.UseCases.Response
{
    public Response()
    {
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(int total, int classified, List<Item> items)
    {
        Message = "OK";
        StatusCode = 200;
        Total = total;
        Classified = classified;
        Items = items;
    }

    public int Total { get; set; }
    public int Classified { get; set; }
    public List<Item> Items { get; set; } = new();
}

public sealed record Item(Guid Id, bool Success, LawSubject? Subject, string? Error = null);