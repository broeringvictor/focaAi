using MediatR;

namespace FocaAi.Application.ProductContext.Products.ListAll;

public readonly record struct Query() : IRequest<Response>;
// Response e ResponseData definidos em arquivos próprios
