using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email
{
    public static partial class IdentityEndpoints
    {
        internal static void MapEmailRequestConfirmationEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/request-confirmation",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    if (string.IsNullOrWhiteSpace(dto.UserName))
                        return Results.BadRequest("Usuário não encontrado.");

                    var resp = await authService.RequestConfirmationEmailAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("IdentityEmailRequestConfirmation")
            .WithSummary("Solicita novo e-mail de confirmação (alias do reenvio).");
        }
    }
}
