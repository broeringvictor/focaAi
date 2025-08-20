using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password
{
    public static partial class IdentityEndpoints
    {
        public static void MapPasswordRequestResetEndpoint(RouteGroupBuilder password)
        {
            password.MapPost("/request-reset",
                async (
                    [FromServices] IAuthService authService,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var resp = await authService.RequestPasswordResetAsync(jwt);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.Password.RequestReset")
            .RequireAuthorization()
            .WithSummary("Solicita o reset de senha do usuário autenticado.");
        }
    }
}
