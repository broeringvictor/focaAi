using FocaAi.Application.SharedContext.Responses;
using BaseResponse = FocaAi.Application.SharedContext.Responses.Response;

namespace FocaAi.Application.ProductContext.Products.Delete;

public sealed class Response : BaseResponse
{
    public Response() { }
    public Response(string message, int statusCode) : base(message, statusCode) { }

    // Sucesso sem conteúdo (soft-delete) => 204
    public static Response SuccessDeleted() => new("Produto removido", 204);
}