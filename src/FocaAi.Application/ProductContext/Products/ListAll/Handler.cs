using FocaAi.Application.ProductContext.Products.ListAll.Contracts;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.ListAll;

public class Handler(IRepository repository) : IRequestHandler<Query, Response>
{
    public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
    {
        var items = await repository.ListAsync(cancellationToken);
        var list = items
            .Where(p => !p.Tracker.IsSoftDeleted())
            .Select(product => new ResponseData(
                product.Id,
                product.Description.Title,
                product.Description.Description,
                product.Description.Note,
                product.Slug.Value,
                product.Amount.Value))
            .ToList();
        return new Response("Lista de produtos", list);
    }
}
