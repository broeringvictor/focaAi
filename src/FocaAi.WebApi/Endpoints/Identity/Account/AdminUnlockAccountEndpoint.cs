using FocaAi.Domain.IdentityContext.UseCases.Contracts;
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
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.UnlockAccountVerifiedByAdminAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Account.UnlockByAdmin")
            .RequireAuthorization()
            .WithSummary("Admin unlock a user's account.");
        }
    }
}
