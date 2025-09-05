using FocaAi.Application.IdentityContext.Email.RequestConfirmation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email;

public static partial class IdentityEndpoints
{
    internal static void MapEmailRequestConfirmationEndpoint(RouteGroupBuilder emailsGroup)
    {
        // POST /api/v1/identity/emails/confirmation/request
        emailsGroup.MapPost("/confirmation/request", async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    if (string.IsNullOrWhiteSpace(dto.UserName))
                        return Results.BadRequest("Usuário não encontrado.");

                    var resp = await mediator.Send(new Command(dto.UserName));
                    return resp.IsSuccess
                        ? Results.Ok(resp.Message)
                        : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .WithName("Emails.Confirmation.Request")
            .WithSummary("Solicita novo envio de e-mail de confirmação.");
    }
}

public sealed record UserNameDto(string UserName);