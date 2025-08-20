using FocaAi.Domain.IdentityContext.UseCases.Contracts;

namespace FocaAi.WebApi.Endpoints.Identity.Tokens
{
    public static partial class IdentityEndpoints
    {
        public static void MapTokensRevokeEndpoint(RouteGroupBuilder identity)
        {
            var tokens = identity.MapGroup("/tokens")
                .WithOpenApi()
                .WithTags("Identity", "Identity - Tokens");

            // POST /api/v1/identity/tokens/revoke
            tokens.MapPost("/revoke", async Task<IResult> (HttpContext context, IAuthService authService) =>
            {
                var jwt = context.Request.Cookies["jwtToken"];
                if (string.IsNullOrWhiteSpace(jwt))
                    return Results.BadRequest("JWT não encontrado nos cookies.");

                var result = await authService.RevokeTokenLogoutAsync(jwt);
                return result.IsStatus ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
            })
            .WithName("Identity.Tokens.Revoke")
            .WithSummary("Revoga o JWT atual e efetua logout.");
        }
    }
}
