using MediatR;

namespace FocaAi.Application.ProductContext.Products.ListAll;

// Adicionados: Page, PageSize, Term (filtro simples por texto)
public readonly record struct Query(
    int Page = 1,
    int PageSize = 10,
    string? Term = null
) : IRequest<Response>;
