using FocaAi.Application.ProductContext.Products.ListAll.Contracts;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.ListAll;

public class Handler(IRepository repository) : IRequestHandler<Query, Response>
{
    public async Task<Response> Handle(Query request, CancellationToken ct)
    {
        var (items, totalItems, page, pageSize) = await repository.ListAsync(
            request.Page,
            request.PageSize,
            request.Term,
            ct);

        var data = items.Select(product => new ResponseData(
                product.Id,
                product.Description.Title,
                product.Description.Description,
                product.Description.Note,
                product.Slug.Value,
                product.Amount.Value))
            .ToList();

        return new Response(data, totalItems, page, pageSize, "Lista de produtos");
    }
}
