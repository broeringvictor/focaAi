using System.Linq;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ListAllQ = FocaAi.Application.ProductContext.Products.ListAll;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapListProductsEndpoint(RouteGroupBuilder group)
    {
        group.MapGet("", ListProductsEndpoint)
            .WithName("ListProducts")
            .WithSummary("Listar produtos")
            .Produces(StatusCodes.Status200OK);
    }

    private static async Task<IResult> ListProductsEndpoint(
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new ListAllQ.Query(), ct);
        return Results.Ok(resp.Items.Select(p => new
        {
            id = p.Id,
            title = p.Title,
            description = p.Description,
            note = p.Note,
            slug = p.Slug,
            price = p.Price
        }));
    }
}
