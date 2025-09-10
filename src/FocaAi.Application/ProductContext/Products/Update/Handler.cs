using FocaAi.Application.ProductContext.Products.Update.Contracts;
using FocaAi.Application.ProductContext.Products.Shared;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.Update;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null || product.Tracker.IsSoftDeleted())
            return new Response("Produto não encontrado", 404);

        var dto = request.Data;
        try
        {
            product.Edit(dto.Title, dto.Description, dto.Note, dto.Slug, dto.PriceAmount);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }

        await repository.UpdateAsync(product, cancellationToken);

        var data = new ResponseData(
            product.Id,
            product.Description.Title,
            product.Description.Description,
            product.Description.Note,
            product.Slug.Value,
            product.Amount.Value);
        return new Response("Produto atualizado", data);
    }
}
