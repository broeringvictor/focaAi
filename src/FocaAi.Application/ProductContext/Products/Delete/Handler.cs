using FocaAi.Application.ProductContext.Products.Delete.Contracts;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.Delete;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null || product.Tracker.IsSoftDeleted())
            return new Response("Produto não encontrado", 404);

        product.Delete();
        await repository.UpdateAsync(product, cancellationToken);
        return Response.SuccessDeleted();
    }
}
