using FocaAi.Application.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using userLogin = FocaAi.Application.IdentityContext.UseCases.Auth.Login;

namespace FocaAi.WebApi.Endpoints.Identity.Auth;

public static partial class IdentityEndpoints
{
    internal static void MapLoginEndpoint(RouteGroupBuilder identity)
    {
        identity.MapPost("/login",
                async (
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
                    var resp = await mediator.Send(new userLogin.Request(dto));
                    if (!resp.IsSuccess || resp.Data is null)
                        return Results.Problem(statusCode: resp.StatusCode, detail: resp.Message);

                    // Issue cookies from domain response data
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
                    httpContext.Response.Cookies.Append("jwtToken", resp.Data.AccessToken, jwtCookieOptions);
                    httpContext.Response.Cookies.Append("jwtRefreshToken", resp.Data.RefreshToken,
                        refreshCookieOptions);

#if DEBUG
                    return Results.Ok(resp.Data);
#else
                    return Results.Ok(resp.Message);
#endif
                })
            .WithName("IdentityLogin")
            .WithSummary("Autentica um usuário e retorna tokens JWT.");
    }
}