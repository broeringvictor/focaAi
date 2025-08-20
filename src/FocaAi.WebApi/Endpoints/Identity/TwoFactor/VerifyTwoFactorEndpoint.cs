using MediatR;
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
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send<FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Response>(
                        new FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Request(dto.UserName, dto.VerificationCode));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.TwoFactor.Verify")
            .WithSummary("Verifica o código e habilita o 2FA para o usuário.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
