using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace FocaAi.Application.ProductContext.Products.GetBySlug;
 
public class Handler : IRequestHandler<Query, Response>
{
    private readonly Contracts.IRepository _repository;

    public Handler(Contracts.IRepository repository) => _repository = repository;

    public async Task<Response> Handle(Query query, CancellationToken cancellationToken)
    {
        var product = await _repository.GetSlugAsync(query.Slug, cancellationToken);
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
