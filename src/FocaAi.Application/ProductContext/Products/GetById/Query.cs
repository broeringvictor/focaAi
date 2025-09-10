using MediatR;

namespace FocaAi.Application.ProductContext.Products.GetById;

public readonly record struct Query(Guid Id) : IRequest<Response>;
// Response e ResponseData definidos em arquivos próprios
