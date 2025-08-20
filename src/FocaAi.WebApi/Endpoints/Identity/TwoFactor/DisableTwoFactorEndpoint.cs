using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor
{
    public static partial class IdentityEndpoints
    {
        public static void MapTwoFactorDisableEndpoint(RouteGroupBuilder twofa)
        {
            twofa.MapPost("/disable",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Disable2FactorAuthenticationForUserAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.TwoFactor.Disable")
            .WithSummary("Desabilita o 2FA para o usuário.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
