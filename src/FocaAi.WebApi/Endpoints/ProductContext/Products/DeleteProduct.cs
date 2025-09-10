using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using DeleteCmd = FocaAi.Application.ProductContext.Products.Delete;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapDeleteProductEndpoint(RouteGroupBuilder group)
    {
        group.MapDelete("/{id:guid}", DeleteProductEndpoint)
            .WithName("DeleteProduct")
            .WithSummary("Remover produto")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DeleteProductEndpoint(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new DeleteCmd.Command(id), ct);
        if (resp.StatusCode == 204) return TypedResults.NoContent();
        if (resp.StatusCode == 404) return TypedResults.NotFound();
        return TypedResults.Problem(title: resp.Message, statusCode: resp.StatusCode);
    }
}
