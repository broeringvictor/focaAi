using MediatR;
using Microsoft.AspNetCore.Mvc;
using AdminUnlock = FocaAi.Application.IdentityContext.Account.AdminUnlock;
using Request = FocaAi.Application.IdentityContext.Account.AdminUnlock.Request;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountUnlockByAdminEndpoint(RouteGroupBuilder account)
    {
        account.MapPost("/unlock/by-admin",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockByAdmin")
            .RequireAuthorization()
            .WithSummary("Admin unlock a user's account.");
    }
}

public sealed record UserNameDto(string UserName);