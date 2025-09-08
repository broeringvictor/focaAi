using MediatR;
using Microsoft.AspNetCore.Mvc;
using VerifyUnlock = FocaAi.Application.IdentityContext.Account.VerifyUnlock;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountUnlockVerifyEndpoint(RouteGroupBuilder account)
    {
        // GET /api/v1/identity/accounts/{userName}/unlock/verify?token=...
        account.MapGet("/{userName}/unlock/verify", async (
                    [FromRoute] string userName,
                    [FromQuery] string token,
                    [FromServices] IMediator mediator) =>
                {
                    if (string.IsNullOrWhiteSpace(userName)) return Results.BadRequest("Username missing");
                    if (string.IsNullOrWhiteSpace(token)) return Results.BadRequest("Token missing");

                    var resp = await mediator.Send(new VerifyUnlock.Command(userName, token));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Accounts.Unlock.Verify")
            .WithSummary("Verifica token de desbloqueio da conta.");
    }
}