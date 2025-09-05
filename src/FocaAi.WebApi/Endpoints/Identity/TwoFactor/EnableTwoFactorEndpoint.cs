using FocaAi.Application.IdentityContext.TwoFactor.RequestCode;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor;

public static partial class IdentityEndpoints
{
    public static void MapTwoFactorEnableEndpoint(RouteGroupBuilder twofa)
    {
        // PUT /api/v1/identity/2fa
        twofa.MapPut("", async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Command(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("TwoFactor.Enable")
            .WithSummary("Inicia habilitação do 2FA enviando código.")
            .WithTags("Identity - TwoFactor");
    }
}