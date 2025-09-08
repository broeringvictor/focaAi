using FocaAi.Application.IdentityContext.TwoFactor.RequestCode;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor;

public static partial class IdentityEndpoints
{
    public static void MapTwoFactorRequestCodeEndpoint(RouteGroupBuilder twofa)
    {
        // POST /api/v1/identity/2fa/code
        twofa.MapPost("/code", async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new Command(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("TwoFactor.Code.Command")
            .WithSummary("Solicita (reenvia) código de 2FA.")
            .WithTags("Identity - TwoFactor");
    }
}

public sealed record UserNameDto(string UserName);