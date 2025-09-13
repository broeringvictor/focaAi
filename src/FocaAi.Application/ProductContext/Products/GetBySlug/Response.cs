using System;

namespace FocaAi.Application.ProductContext.Products.GetBySlug;

public sealed class Response : SharedContext.Responses.Response
{
    public Response() : base(string.Empty, 200) { }

    public Response(string message, int statusCode) : base(message, statusCode) { }

    public Response(string message, ResponseData data) : base(message, 200)
    {
        Data = data;
    }

    public ResponseData? Data { get; init; }
    public Guid? Id => Data?.Id;
    public string? Title => Data?.Title;
}