using System.Security.Claims;
using System.Text;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Profile
{
    public static partial class IdentityEndpoints
    {
        public static void MapProfileGetEndpoint(RouteGroupBuilder profile)
        {
            profile.MapGet("/",
                async Task<Results<Ok<string>, NotFound<string>>>(
                    ClaimsPrincipal claimsPrincipal,
                    [FromServices] UserManager<ExtendIdentityUser> userManager) =>
                {
                    var user = await userManager.GetUserAsync(claimsPrincipal);
                    if (user is null)
                        return TypedResults.NotFound("Usuário não encontrado ou não autenticado.");

                    var roles = await userManager.GetRolesAsync(user);
                    var userDetails = new StringBuilder()
                        .AppendLine($"Nome de Usuário: {user.UserName}")
                        .AppendLine($"Nome Completo: {user.FullName}")
                        .AppendLine($"Email: {user.Email}")
                        .AppendLine($"Perfis: {string.Join(", ", roles)}")
                        .ToString();

                    return TypedResults.Ok(userDetails);
                })
            .RequireAuthorization()
            .WithName("Identity.Profile.Get")
            .WithSummary("Obtém os detalhes do perfil do usuário.");
        }
    }
}
