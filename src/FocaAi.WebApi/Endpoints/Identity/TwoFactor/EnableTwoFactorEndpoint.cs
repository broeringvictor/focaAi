using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor
{
    public static partial class IdentityEndpoints
    {
        public static void MapTwoFactorEnableEndpoint(RouteGroupBuilder twofa)
        {
            // O grupo /2fa já foi criado em IdentityApiV1.cs.
            twofa.MapPost("/enable",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Enable2FactorAuthenticationForUserAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.TwoFactor.Enable")
            .WithSummary("Envia o código e inicia a habilitação do 2FA por e-mail.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
