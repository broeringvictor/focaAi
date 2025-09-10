using MediatR;

namespace FocaAi.Application.ProductContext.Products.Delete;

public readonly record struct Command(Guid Id) : IRequest<Response>;
// Response definido agora em Response.cs
