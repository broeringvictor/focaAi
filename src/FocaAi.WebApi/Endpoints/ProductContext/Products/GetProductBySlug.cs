using MediatR;
using Microsoft.AspNetCore.Mvc;
using GetBySlug = FocaAi.Application.ProductContext.Products.GetBySlug;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapGetProductBySlugEndpoint(RouteGroupBuilder group)
    {
       
        group.MapGet(
                "/{slug}",
                GetProductBySlugEndpoint)
            .WithName("GetProductBySlug")
            .WithSummary("Buscar produto pelo Slug")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetProductBySlugEndpoint(
        [FromRoute] string slug,
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new GetBySlug.Query(slug), ct);
        if (resp.Data is null) return Results.NotFound();
        var p = resp.Data;
        return Results.Ok(new
        {
            id = p.Id,
            title = p.Title,
            description = p.Description,
            note = p.Note,
            slug = p.Slug,
            price = p.Price
        });
    }
}
