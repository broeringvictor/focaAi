using FocaAi.Domain.IdentityContext.UseCases.Contracts;

namespace FocaAi.WebApi.Endpoints.Identity.Tokens
{
    public static partial class IdentityEndpoints
    {
        public static void MapTokensRefreshEndpoint(RouteGroupBuilder identity)
        {
            var tokens = identity.MapGroup("/tokens")
                .WithOpenApi()
                .WithTags("Identity - Tokens");

            // POST /api/v1/identity/tokens/refresh
            tokens.MapPost("/refresh", async (IAuthService authService, HttpContext context) =>
            {
                var jwt = context.Request.Cookies["jwtToken"];
                var refresh = context.Request.Cookies["jwtRefreshToken"];
                if (string.IsNullOrWhiteSpace(jwt) || string.IsNullOrWhiteSpace(refresh))
                    return Results.BadRequest("Tokens não encontrados nos cookies.");

                var result = await authService.RefreshTokenAsync(jwt, refresh);

#if DEBUG
                return result.IsStatus ? Results.Ok(result) : Results.BadRequest(result.Message);
#else
                return result.IsStatus ? Results.Ok("JWT atualizado com sucesso.")
                                       : Results.BadRequest(result.Message);
#endif
            })
            .WithName("Identity.Tokens.Refresh")
            .WithSummary("Atualiza o JWT usando o Refresh Token.");
        }
    }
}
