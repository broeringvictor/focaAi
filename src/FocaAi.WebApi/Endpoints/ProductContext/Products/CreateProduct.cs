using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using CreateCmd = FocaAi.Application.ProductContext.Products.Create;

namespace FocaAi.WebApi.Endpoints.ProductContext.Products;

public static partial class ProductApi
{
    internal static void MapCreateProductEndpoint(RouteGroupBuilder group)
    {
        group.MapPost("", CreateProductEndpoint)
            .WithName("CreateProduct")
            .WithSummary("Criar produto")
            .WithDescription("Cria um produto e retorna os dados básicos")
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Created<object>, ProblemHttpResult>> CreateProductEndpoint(
        [FromBody] CreateCmd.CreateProductDto dto,
        [FromServices] IMediator mediator,
        CancellationToken ct)
    {
        var resp = await mediator.Send(new CreateCmd.Command(dto), ct);
        if (resp.Data is null)
            return TypedResults.Problem(title: resp.Message, statusCode: resp.StatusCode);

        var body = new
        {
            id = resp.Id,
            title = resp.Title,
            description = resp.Description,
            note = resp.Note,
            slug = resp.Slug,
            price = resp.Price
        };
        return TypedResults.Created($"/api/v1/products/{resp.Id}", (object)body);
    }
}
