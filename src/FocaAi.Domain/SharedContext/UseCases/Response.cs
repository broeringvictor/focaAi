namespace FocaAi.Domain.SharedContext.UseCases;

public abstract class Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }


    protected Response()
    {
    }

    public string Message { get; protected set; } = string.Empty;
    public int StatusCode { get; protected set; }
    public bool IsSuccess => StatusCode >= 200 && StatusCode <= 299;
}