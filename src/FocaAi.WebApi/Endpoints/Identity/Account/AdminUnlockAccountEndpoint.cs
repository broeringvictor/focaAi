using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using MediatR;
using AdminUnlock = FocaAi.Domain.IdentityContext.UseCases.Account.AdminUnlock;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Account
{
    public static partial class IdentityEndpoints
    {
        public static void MapAccountUnlockByAdminEndpoint(RouteGroupBuilder account)
        {
            account.MapPost("/unlock/by-admin",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new AdminUnlock.Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockByAdmin")
            .RequireAuthorization()
            .WithSummary("Admin unlock a user's account.");
        }
    }
}
