using MediatR;
using Microsoft.AspNetCore.Mvc;
using Request = FocaAi.Application.IdentityContext.Account.RequestUnlock.Request;
using RequestUnlock = FocaAi.Application.IdentityContext.Account.RequestUnlock;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountRequestUnlockEndpoint(RouteGroupBuilder account)
    {
        account.MapPost("/unlock/request",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockRequest")
            .WithSummary("User request to unlock their account (email sent).");
    }
}