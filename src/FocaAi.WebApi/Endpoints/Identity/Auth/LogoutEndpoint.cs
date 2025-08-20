using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Auth
{
    public static partial class IdentityEndpoints
    {
        internal static void MapLogoutEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/logout",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromServices] SignInManager<ExtendIdentityUser> signInManager,
                    HttpContext context) =>
                {
                    await signInManager.SignOutAsync();
                    context.Response.Cookies.Delete("jwtToken");
                    context.Response.Cookies.Delete("jwtRefreshToken");
                    return TypedResults.Ok("Logout realizado com sucesso.");
                })
            .WithName("IdentityLogout")
            .RequireAuthorization()
            .WithSummary("Realiza logout do usuário.");
        }
    }
}

