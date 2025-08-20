using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FocaAi.WebApi.Endpoints.Identity.Password
{
    public static partial class IdentityEndpoints
    {
        public static void MapPasswordVerifyResetEndpoint(RouteGroupBuilder password)
        {
            password.MapPost("/verify-reset",
                async (
                    [FromBody] global::FocaAi.WebApi.Endpoints.Identity.Auth.IdentityEndpoints.VerifyPasswordResetDto dto,
                    [FromServices] IAuthService authService,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var resp = await authService.VerifyPasswordResetAsync(jwt, dto.Token, dto.NewPassword, dto.OldPassword);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Identity.Password.VerifyReset")
            .RequireAuthorization()
            .WithSummary("Confirma o reset de senha com o token enviado ao usuário.");
        }
    }
}
