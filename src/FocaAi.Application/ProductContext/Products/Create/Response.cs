using FocaAi.Application.SharedContext.Responses;
using BaseResponse = FocaAi.Application.SharedContext.Responses.Response;

namespace FocaAi.Application.ProductContext.Products.Create;

public sealed class Response : BaseResponse
{
    public Response() { }
    public Response(string message, int statusCode) : base(message, statusCode) { }
    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 201;
        Data = data;
    }

    public ResponseData? Data { get; init; }
    public Guid? Id => Data?.Id;
    public string? Title => Data?.Title;

    // Added convenience properties so endpoints can access these directly
    public string? Description => Data?.Description;
    public string? Note => Data?.Note;
    public string? Slug => Data?.Slug;
    public decimal? Price => Data is not null ? Data.Price : null;
}