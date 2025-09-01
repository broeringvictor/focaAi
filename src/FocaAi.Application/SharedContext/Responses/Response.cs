namespace FocaAi.Application.SharedContext.Responses;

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

    // Added optional error code for richer client error handling
    public string? ErrorCode { get; protected set; }

    public void SetError(string code)
    {
        ErrorCode = code;
    }
}