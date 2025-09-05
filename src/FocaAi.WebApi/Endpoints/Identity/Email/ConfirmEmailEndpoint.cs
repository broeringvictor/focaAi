using FocaAi.Application.IdentityContext.Email.ConfirmEmail;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email;

public static partial class IdentityEndpoints
{
    internal static void MapEmailConfirmEndpoint(RouteGroupBuilder emailsGroup)
    {
        // GET /api/v1/identity/emails/confirmation?userName=&token=
        emailsGroup.MapGet("/confirmation", async (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Request(userName, token));
                    return resp.IsSuccess
                        ? Results.Ok(resp.Message)
                        : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .WithName("Emails.Confirmation.Verify")
            .WithSummary("Confirma o e-mail de um usuário.");
    }
}