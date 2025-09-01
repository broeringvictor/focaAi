using FocaAi.Application.IdentityContext.UseCases.Email.RequestConfirmation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email;

public static partial class IdentityEndpoints
{
    internal static void MapEmailRequestConfirmationEndpoint(RouteGroupBuilder identity)
    {
        identity.MapPost("/request-confirmation",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    if (string.IsNullOrWhiteSpace(dto.UserName))
                        return Results.BadRequest("Usuário não encontrado.");

                    var resp = await mediator.Send(new Request(dto.UserName));
                    return resp.IsSuccess
                        ? Results.Ok(resp.Message)
                        : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .WithName("IdentityEmailRequestConfirmation")
            .WithSummary("Solicita novo e-mail de confirmação (alias do reenvio).");
    }
}

public sealed record UserNameDto(string UserName);