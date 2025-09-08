using MediatR;
using Microsoft.AspNetCore.Mvc;
using RequestUnlock = FocaAi.Application.IdentityContext.Account.RequestUnlock;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountRequestUnlockEndpoint(RouteGroupBuilder account)
    {
        // POST /api/v1/identity/accounts/{userName}/unlock/request
        account.MapPost("/{userName}/unlock/request", async (
                    [FromRoute] string userName,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new RequestUnlock.Command(userName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Accounts.Unlock.Request")
            .WithSummary("Usuário solicita desbloqueio (e-mail enviado).");
    }
}