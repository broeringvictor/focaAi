using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using MediatR;
using VerifyUnlock = FocaAi.Domain.IdentityContext.UseCases.Account.VerifyUnlock;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Account
{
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

                    var resp = await mediator.Send(new VerifyUnlock.Request(userName, token));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockVerify")
            .WithSummary("Verify unlock account by email link.");
        }
    }
}
