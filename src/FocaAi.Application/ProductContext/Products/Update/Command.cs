using MediatR;

namespace FocaAi.Application.ProductContext.Products.Update;

public readonly record struct Command(Guid Id, UpdateProductDto Data) : IRequest<Response>;
// Response definido em Response.cs
