using FocaAi.Application.IdentityContext.TwoFactor.Disable;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor;

public static partial class IdentityEndpoints
{
    public static void MapTwoFactorDisableEndpoint(RouteGroupBuilder twofa)
    {
        // DELETE /api/v1/identity/2fa
        twofa.MapDelete("", async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Command(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("TwoFactor.Disable")
            .WithSummary("Desabilita o 2FA para o usuário.")
            .WithTags("Identity - TwoFactor");
    }
}