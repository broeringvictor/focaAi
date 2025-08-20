using MediatR;
using RequestUnlock = FocaAi.Domain.IdentityContext.UseCases.Account.RequestUnlock;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Account
{
    public static partial class IdentityEndpoints
    {
        public static void MapAccountRequestUnlockEndpoint(RouteGroupBuilder account)
        {
            account.MapPost("/unlock/request",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new RequestUnlock.Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockRequest")
            .WithSummary("User request to unlock their account (email sent).");
        }
    }
}
