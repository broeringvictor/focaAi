using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using MediatR;
using LockAccount = FocaAi.Domain.IdentityContext.UseCases.Account.Lock;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Account
{
    public static partial class IdentityEndpoints
    {
        public static void MapAccountLockEndpoint(RouteGroupBuilder account)
        {
            account.MapPost("/lock",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new LockAccount.Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.Lock")
            .RequireAuthorization()
            .WithSummary("Admin lock a user's account.");
        }
    }
}
