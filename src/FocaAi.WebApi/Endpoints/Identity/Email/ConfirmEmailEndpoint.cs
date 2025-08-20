using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email
{
    public static partial class IdentityEndpoints
    {
        internal static void MapEmailConfirmEndpoint(RouteGroupBuilder identity)
        {
            identity.MapGet("/confirm",
                async (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] IAuthService authService) =>
                {
                    if (string.IsNullOrWhiteSpace(userName)) return Results.BadRequest("Nome de usuário é obrigatório.");
                    if (string.IsNullOrWhiteSpace(token)) return Results.BadRequest("Token é obrigatório.");

                    var resp = await authService.VerifyEmailConfirmationAsync(userName, token);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("IdentityEmailConfirm")
            .WithSummary("Confirma o e-mail de um novo usuário.");
        }
    }
}
