using MediatR;
using Microsoft.AspNetCore.Mvc;
using LockAccount = FocaAi.Application.IdentityContext.Account.Lock;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountLockEndpoint(RouteGroupBuilder account)
    {
        // POST /api/v1/identity/accounts/{userName}/lock
        account.MapPost("/{userName}/lock", async (
                    [FromRoute] string userName,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new LockAccount.Command(userName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Accounts.Lock")
            .RequireAuthorization()
            .WithSummary("Bloqueia a conta de um usuário.");
    }
}