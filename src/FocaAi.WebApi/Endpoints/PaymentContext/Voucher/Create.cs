using System.Security.Claims;
using FocaAi.Application.PaymentContext.Vouncher.Create;
using MediatR;

namespace FocaAi.WebApi.Endpoints.PaymentContext.Vouncher;

public static partial class PaymentApiV1
{
    public static void MapCreateVoucher(IEndpointRouteBuilder group)
    {
        group.MapPost("/", CreateVoucherEndpoint)
             .WithName("CreateVoucher")
             .Produces<Response>(201)
             .Produces<Response>(400)
             .Produces<Response>(409);
    }

    private static async Task<IResult> CreateVoucherEndpoint(
        HttpContext http,
        IMediator mediator,
        CommandBody body,
        CancellationToken ct)
    {
        // Email vem dos claims (ignora qualquer valor do body)
        var email = http.User.FindFirstValue(ClaimTypes.Email) ?? http.User.FindFirstValue("email");
        if (string.IsNullOrWhiteSpace(email))
        {
            return Results.Json(new Response("E-mail do criador não encontrado nos claims.", 400),
                statusCode: 400);
        }

        var cmd = new Command(
            Code: body.Code,
            Amount: body.Amount,
            Title: body.Title,
            Description: body.Description,
            Note: body.Note,
            StartDateUtc: body.StartDateUtc,
            EndDateUtc: body.EndDateUtc,
            CreatedByEmail: email
        );

        var resp = await mediator.Send(cmd, ct);

        // Sucesso (201)
        if (resp.StatusCode == 201 && resp.Data is not null)
        {
            var location = $"/api/v1/payment/voucher/{resp.Data.Id}";
            return Results.Created(location, resp);
        }

        // Erros padronizados (400/409/etc)
        return Results.Json(resp, statusCode: resp.StatusCode);
    }

    // DTO de entrada da requisição
    public sealed record CommandBody(
        string Code,
        decimal Amount,
        string Title,
        string? Description,
        string? Note,
        DateTime StartDateUtc,
        DateTime EndDateUtc);
}