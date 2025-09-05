using FocaAi.Domain.IdentityContext.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Application.IdentityContext.Tokens.Refresh;
using FocaAi.Application.IdentityContext.Tokens.Revoke;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Command = FocaAi.Application.IdentityContext.Tokens.Refresh.Command;
using userLogin = FocaAi.Application.IdentityContext.Auth.Login;

namespace FocaAi.WebApi.Endpoints.Identity.Sessions;

public static partial class IdentityEndpoints
{
    internal static void MapSessionCreateEndpoint(RouteGroupBuilder sessionsGroup) => MapLoginEndpoint(sessionsGroup);
    internal static void MapSessionDeleteCurrentEndpoint(RouteGroupBuilder sessionsGroup) => MapLogoutEndpoint(sessionsGroup);
    internal static void MapSessionRefreshEndpoint(RouteGroupBuilder sessionsGroup) => MapTokensRefreshEndpoint(sessionsGroup);
    internal static void MapSessionRevokeEndpoint(RouteGroupBuilder sessionsGroup) => MapTokensRevokeEndpoint(sessionsGroup);

    private static void MapLoginEndpoint(RouteGroupBuilder sessionsGroup)
    {
        sessionsGroup.MapPost("", async (
                    [FromBody] userLogin.LoginDto dto,
                    [FromServices] IMediator mediator,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IOptions<IdentityOptions> identityOptions,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext httpContext) =>
                {
                    var resp = await mediator.Send(new userLogin.Command(dto));
                    if (!resp.IsSuccess || resp.Data is null)
                        return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);

                    var jwtCookieOptions = new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Expires = resp.Data.AccessTokenExpires };
                    var refreshCookieOptions = new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Expires = resp.Data.RefreshTokenExpires };
                    httpContext.Response.Cookies.Append("jwtToken", resp.Data.AccessToken, jwtCookieOptions);
                    httpContext.Response.Cookies.Append("jwtRefreshToken", resp.Data.RefreshToken, refreshCookieOptions);
#if DEBUG
                    return Results.Ok(resp.Data);
#else
                    return Results.Ok(resp.Message);
#endif
                })
            .WithName("Sessions.Create")
            .WithSummary("Cria sessão (login) e emite tokens.");
    }

    private static void MapLogoutEndpoint(RouteGroupBuilder sessionsGroup)
    {
        sessionsGroup.MapDelete("/current", async (
                    [FromServices] SignInManager<ExtendIdentityUser> signInManager,
                    HttpContext context) =>
                {
                    await signInManager.SignOutAsync();
                    context.Response.Cookies.Delete("jwtToken");
                    context.Response.Cookies.Delete("jwtRefreshToken");
                    return Results.Ok("Sessão encerrada.");
                })
            .WithName("Sessions.DeleteCurrent")
            .RequireAuthorization()
            .WithSummary("Encerra a sessão atual (logout).");
    }

    private static void MapTokensRefreshEndpoint(RouteGroupBuilder sessionsGroup)
    {
        sessionsGroup.MapPost("/refresh", async (HttpContext context, IMediator mediator) =>
            {
                var jwt = context.Request.Cookies["jwtToken"]; var refresh = context.Request.Cookies["jwtRefreshToken"]; if (string.IsNullOrWhiteSpace(jwt) || string.IsNullOrWhiteSpace(refresh)) return Results.BadRequest("Tokens não encontrados nos cookies.");
                var resp = await mediator.Send(new Command(jwt, refresh));
                if (!resp.IsSuccess || resp.Data is null) return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                var jwtCookieOptions = new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Expires = resp.Data.AccessTokenExpires };
                var refreshCookieOptions = new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Expires = resp.Data.RefreshTokenExpires };
                context.Response.Cookies.Append("jwtToken", resp.Data.AccessToken, jwtCookieOptions);
                context.Response.Cookies.Append("jwtRefreshToken", resp.Data.RefreshToken, refreshCookieOptions);
#if DEBUG
                return Results.Ok(resp.Data);
#else
                return Results.Ok("JWT atualizado com sucesso.");
#endif
            })
            .WithName("Sessions.Refresh")
            .WithSummary("Atualiza tokens de sessão usando refresh token.");
    }

    private static void MapTokensRevokeEndpoint(RouteGroupBuilder sessionsGroup)
    {
        sessionsGroup.MapDelete("/current/revoke", async (HttpContext context, IMediator mediator) =>
            {
                var jwt = context.Request.Cookies["jwtToken"]; if (string.IsNullOrWhiteSpace(jwt)) return Results.BadRequest("JWT não encontrado nos cookies.");
                var resp = await mediator.Send(new FocaAi.Application.IdentityContext.Tokens.Revoke.Command(jwt));
                if (!resp.IsSuccess) return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);
                context.Response.Cookies.Delete("jwtToken"); context.Response.Cookies.Delete("jwtRefreshToken");
                return Results.Ok(resp.Message);
            })
            .WithName("Sessions.RevokeCurrent")
            .WithSummary("Revoga tokens da sessão atual e limpa cookies.");
    }
}
