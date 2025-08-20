using FocaAi.Domain.IdentityContext.UseCases.Contracts;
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
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.RequestUnlockAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockRequest")
            .WithSummary("User request to unlock their account (email sent).");
        }
    }
}
