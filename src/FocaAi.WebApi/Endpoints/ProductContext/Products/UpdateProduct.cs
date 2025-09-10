using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UpdateCmd = FocaAi.Application.ProductContext.Products.Update;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapUpdateProductEndpoint(RouteGroupBuilder group)
    {
        group.MapPut("/{id:guid}", UpdateProductEndpoint)
            .WithName("UpdateProduct")
            .WithSummary("Atualizar produto")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<Results<Ok<object>, NotFound, ProblemHttpResult>> UpdateProductEndpoint(
        [FromRoute] Guid id,
        [FromBody] UpdateCmd.UpdateProductDto dto,
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new UpdateCmd.Command(id, dto), ct);
        if (resp.Data is null)
            return resp.StatusCode == 404
                ? TypedResults.NotFound()
                : TypedResults.Problem(title: resp.Message, statusCode: resp.StatusCode);

        var p = resp.Data;
        var body = new
        {
            id = p.Id,
            title = p.Title,
            description = p.Description,
            note = p.Note,
            slug = p.Slug,
            price = p.Price
        };
        return TypedResults.Ok((object)body);
    }
}
