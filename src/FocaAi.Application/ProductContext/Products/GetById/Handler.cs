using FocaAi.Application.ProductContext.Products.GetById.Contracts;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.GetById;

public class Handler(IRepository repository) : IRequestHandler<Query, Response>
{
    public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null || product.Tracker.IsSoftDeleted())
            return new Response("Produto não encontrado", 404);

        var data = new ResponseData(
            product.Id,
            product.Description.Title,
            product.Description.Description,
            product.Description.Note,
            product.Slug.Value,
            product.Amount.Value);
        return new Response("Produto encontrado", data);
    }
}
