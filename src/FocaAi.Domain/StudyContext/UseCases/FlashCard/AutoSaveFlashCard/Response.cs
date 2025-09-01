namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public class Response : Domain.SharedContext.UseCases.Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message)
    {
        Message = message;
        StatusCode = 200;
    }

    // Added for autosave ETag groundwork
    public string? ETag { get; set; }
    public string? ContentHash { get; set; }
}