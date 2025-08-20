using FocaAi.Domain.IdentityContext.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.TwoFactor
{
    public static partial class IdentityEndpoints
    {
        public static void MapTwoFactorRequestCodeEndpoint(RouteGroupBuilder twofa)
        {
            twofa.MapPost("/request-code",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    var resp = await mediator.Send(new FocaAi.Domain.IdentityContext.UseCases.TwoFactor.RequestCode.Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.TwoFactor.RequestCode")
            .WithSummary("Solicita o reenvio do código de 2FA por e-mail.")
            .WithTags("Identity - TwoFactor");
        }
    }
}
