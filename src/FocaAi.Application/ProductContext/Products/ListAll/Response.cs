using FocaAi.Application.SharedContext.Responses;
using BaseResponse = FocaAi.Application.SharedContext.Responses.Response;

namespace FocaAi.Application.ProductContext.Products.ListAll;

public sealed class Response : BaseResponse
{
    public Response() { }
    public Response(string message, int statusCode) : base(message, statusCode) { }
    public Response(string message, List<ResponseData> items)
    {
        Message = message;
        StatusCode = 200;
        Items = items;
    }
    public List<ResponseData> Items { get; init; } = new();
}