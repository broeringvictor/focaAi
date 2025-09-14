namespace FocaAi.Application.PaymentContext.Vouncher.Create;

public sealed class Response : SharedContext.Responses.Response
{
    public Response()
    {
    }

    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 201;
        Data = data;
    }

    public ResponseData? Data { get; init; }

}