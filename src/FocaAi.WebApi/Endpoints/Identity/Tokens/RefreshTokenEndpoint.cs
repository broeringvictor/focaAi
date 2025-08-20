using MediatR;
using FocaAi.Domain.IdentityContext.UseCases.Tokens.Refresh;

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
            tokens.MapPost("/refresh", async (HttpContext context, IMediator mediator) =>
            {
                var jwt = context.Request.Cookies["jwtToken"];
                var refresh = context.Request.Cookies["jwtRefreshToken"];
                if (string.IsNullOrWhiteSpace(jwt) || string.IsNullOrWhiteSpace(refresh))
                    return Results.BadRequest("Tokens não encontrados nos cookies.");

                var resp = await mediator.Send(new Request(jwt, refresh));
                if (!resp.IsSuccess || resp.Data is null)
                    return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);

                // Update cookies with new tokens
                var jwtCookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = resp.Data.AccessTokenExpires
                };
                var refreshCookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = resp.Data.RefreshTokenExpires
                };

                context.Response.Cookies.Append("jwtToken", resp.Data.AccessToken, jwtCookieOptions);
                context.Response.Cookies.Append("jwtRefreshToken", resp.Data.RefreshToken, refreshCookieOptions);

#if DEBUG
                return Results.Ok(resp.Data);
#else
                return Results.Ok("JWT atualizado com sucesso.");
#endif
            })
            .WithName("Identity.Tokens.Refresh")
            .WithSummary("Atualiza o JWT usando o Refresh Token.");
        }
    }
}
