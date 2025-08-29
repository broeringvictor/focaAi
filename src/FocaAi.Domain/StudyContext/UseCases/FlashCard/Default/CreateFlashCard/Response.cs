namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;

public class Response : SharedContext.UseCases.Response
{
    protected Response()
    {
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 201;
        Data = data;
    }

    public ResponseData? Data { get; set; }

    // Convenience pass-through for optimistic UI (serialized at top-level)
    public Guid? Id => Data?.Id;
    public string? Title => Data?.Title;
    public int? SubjectsId => Data?.SubjectsId.HasValue == true ? (int)Data.SubjectsId.Value : null;
}