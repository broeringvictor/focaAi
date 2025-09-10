using BaseResponse = FocaAi.Application.SharedContext.Responses.Response;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.Create;

public readonly record struct Command(CreateProductDto Data) : IRequest<Response>;
// Response definido em Response.cs
