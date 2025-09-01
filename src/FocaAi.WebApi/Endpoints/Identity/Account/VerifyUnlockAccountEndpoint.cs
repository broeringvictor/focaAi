using MediatR;
using Microsoft.AspNetCore.Mvc;
using Request = FocaAi.Application.IdentityContext.Account.VerifyUnlock.Request;
using VerifyUnlock = FocaAi.Application.IdentityContext.Account.VerifyUnlock;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountUnlockVerifyEndpoint(RouteGroupBuilder account)
    {
        account.MapGet("/unlock/verify",
                async (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] IMediator mediator) =>
                {
                    if (string.IsNullOrWhiteSpace(userName)) return Results.BadRequest("Username is missing");
                    if (string.IsNullOrWhiteSpace(token)) return Results.BadRequest("Token is missing");

                    var resp = await mediator.Send(new Request(userName, token));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockVerify")
            .WithSummary("Verify unlock account by email link.");
    }
}