using FocaAi.Domain.IdentityContext.UseCases.Contracts;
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
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.LockAccountAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.Lock")
            .RequireAuthorization()
            .WithSummary("Admin lock a user's account.");
        }
    }
}
