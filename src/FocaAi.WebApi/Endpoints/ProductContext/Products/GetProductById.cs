using MediatR;
using Microsoft.AspNetCore.Mvc;
using GetByIdQ = FocaAi.Application.ProductContext.Products.GetById;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapGetProductByIdEndpoint(RouteGroupBuilder group)
    {
        group.MapGet("/id={id:guid}", GetProductByIdEndpoint)
            .WithName("GetProductById")
            .WithSummary("Bucar pelo Id")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetProductByIdEndpoint(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new GetByIdQ.Query(id), ct);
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
