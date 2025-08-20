using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor
{
    public static partial class IdentityEndpoints
    {
        public static void MapTwoFactorVerifyEndpoint(RouteGroupBuilder twofa)
        {
            twofa.MapPost("/verify",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.Verify2FaDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Verify2FactorAuthenticationAsync(dto.UserName, dto.VerificationCode);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.TwoFactor.Verify")
            .WithSummary("Verifica o código e habilita o 2FA para o usuário.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
