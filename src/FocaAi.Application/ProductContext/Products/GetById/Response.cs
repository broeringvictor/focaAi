using FocaAi.Application.SharedContext.Responses;
using BaseResponse = FocaAi.Application.SharedContext.Responses.Response;

namespace FocaAi.Application.ProductContext.Products.GetById;

public sealed class Response : BaseResponse
{
    public Response() { }
    public Response(string message, int statusCode) : base(message, statusCode) { }
    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }
    public ResponseData? Data { get; init; }
    public Guid? Id => Data?.Id;
    public string? Title => Data?.Title;
}