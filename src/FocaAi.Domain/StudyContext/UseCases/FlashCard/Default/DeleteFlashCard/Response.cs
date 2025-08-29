namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard;

public class Response : SharedContext.UseCases.Response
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

    public Guid? Id { get; set; }
    public int? SubjectsId { get; set; }
}