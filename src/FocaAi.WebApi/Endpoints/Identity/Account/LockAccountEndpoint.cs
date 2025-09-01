using MediatR;
using Microsoft.AspNetCore.Mvc;
using LockAccount = FocaAi.Application.IdentityContext.Account.Lock;
using Request = FocaAi.Application.IdentityContext.Account.Lock.Request;

namespace FocaAi.WebApi.Endpoints.Identity.Account;

public static partial class IdentityEndpoints
{
    public static void MapAccountLockEndpoint(RouteGroupBuilder account)
    {
        account.MapPost("/lock",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.Lock")
            .RequireAuthorization()
            .WithSummary("Admin lock a user's account.");
    }
}