using FocaAi.Application.ProductContext.Products.Delete.Contracts;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.Delete;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(request.Id, ct);
        if (product is null || product.Tracker.IsSoftDeleted())
            return new Response("Produto não encontrado", 404);

        product.Delete();
        await repository.UpdateAsync(product, ct);
        return Response.SuccessDeleted();
    }
}
