using FocaAi.Application.PaymentContext.Orders.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.PaymentContext.Orders;

public static partial class PaymentApiV1
{
    public static IEndpointRouteBuilder MapCreateOrder(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/orders").WithTags("Orders");

        group.MapPost("/", CreateOrderEndpoint)
             .Produces<Response>(StatusCodes.Status201Created)
             .ProducesProblem(StatusCodes.Status400BadRequest);

        return app;
    }

    private static async Task<IResult> CreateOrderEndpoint([FromBody] Command command, IMediator mediator, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        var location = $"/api/v1/orders/{result.Data.Id}";
        return Results.Created(location, result);
    }
}

