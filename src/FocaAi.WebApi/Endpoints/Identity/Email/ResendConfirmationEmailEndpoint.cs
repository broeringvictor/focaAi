using FocaAi.Domain.IdentityContext.UseCases.Email.ResendConfirmation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email
{
    public static partial class IdentityEndpoints
    {
        internal static void MapEmailResendConfirmationEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/resend-confirmation",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IMediator mediator) =>
                {
                    if (string.IsNullOrWhiteSpace(dto.UserName))
                        return Results.BadRequest("Usuário não encontrado.");

                    var resp = await mediator.Send(new Request(dto.UserName));
                    return resp.IsSuccess ? Results.Ok(resp.Message) : Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                })
            .WithName("IdentityEmailResendConfirmation")
            .WithSummary("Reenvia o e-mail de confirmação.");
        }
    }
}
