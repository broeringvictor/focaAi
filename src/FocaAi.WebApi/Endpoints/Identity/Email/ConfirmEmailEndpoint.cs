using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Email
{
    public static partial class IdentityEndpoints
    {
        internal static void MapEmailConfirmEndpoint(RouteGroupBuilder identity)
        {
            identity.MapGet("/email/confirm",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] UserManager<ExtendIdentityUser> userManager) =>
                {
                    if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(token))
                        return TypedResults.BadRequest("Nome de usuário e token são obrigatórios.");

                    var user = await userManager.FindByNameAsync(userName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    var result = await userManager.ConfirmEmailAsync(user, token);
                    if (result.Succeeded)
                        return TypedResults.Ok("E-mail confirmado com sucesso. Você já pode fazer o login.");

                    return TypedResults.BadRequest($"Falha ao confirmar o e-mail: {string.Join("\n", result.Errors.Select(e => e.Description))}");
                })
            .WithName("IdentityEmailConfirm")
            .WithSummary("Confirma o e-mail de um novo usuário.");
        }
    }
}

