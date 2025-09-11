using FocaAi.Application.ProductContext.Products.Create.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using MediatR;

namespace FocaAi.Application.ProductContext.Products.Create;

public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken ct)
    {
        var dto = command.Data;
        // Validações básicas (DataAnnotations seriam aplicadas em camada superior se usado Validator)
        if (string.IsNullOrWhiteSpace(dto.Title))
            return new Response("Título é obrigatório", 400);
        if (string.IsNullOrWhiteSpace(dto.Slug))
            return new Response("Slug é obrigatório", 400);

        // Nova: verificação de unicidade
        var normalizedSlug = dto.Slug.Trim();
        if (await repository.ExistsBySlugAsync(normalizedSlug, ct))
            return new Response("Já existe um produto com este slug.", 409);

        Product product;
        try
        {
            product = Product.Create(
                title: dto.Title,
                description: dto.Description,
                note: dto.Note,
                slugRaw: normalizedSlug,
                priceAmount: dto.Price);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }

        await repository.AddAsync(product, ct);

        var data = new ResponseData(
            product.Id,
            product.Description.Title,
            product.Description.Description,
            product.Description.Note,
            product.Slug.Value,
            product.Amount.Value);
        return new Response("Produto criado", data);
    }
}
