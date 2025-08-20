using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FocaAi.WebApi.Endpoints.Identity.Auth
{
    public static partial class IdentityEndpoints
    {
        internal static void MapLoginEndpoint(RouteGroupBuilder identity)
        {
            identity.MapPost("/login",
                async (
                    [FromBody] LoginUserModel loginModel,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] SignInManager<ExtendIdentityUser> signInManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IOptions<IdentityOptions> identityOptions,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext httpContext) =>
                {
                    var user = await userManager.FindByNameAsync(loginModel.UserName);
                    if (user is null)
                        return Results.BadRequest("Credenciais inválidas.");

                    if (identityOptions.Value.SignIn.RequireConfirmedEmail && !await userManager.IsEmailConfirmedAsync(user))
                        return Results.BadRequest("E-mail ainda não confirmado.");

                    var result = await signInManager.PasswordSignInAsync(user, loginModel.Password, loginModel.IsPersistent, lockoutOnFailure: true);

                    if (result.IsLockedOut || result.IsNotAllowed)
                    {
                        var lockoutMins = identityOptions.Value.Lockout.DefaultLockoutTimeSpan.TotalMinutes;
                        var msg = result.IsLockedOut
                            ? $"Conta bloqueada. Tente novamente em {lockoutMins} minutos."
                            : "Login não permitido. Contate o administrador.";
                        return Results.BadRequest(msg);
                    }

                    if (result.RequiresTwoFactor)
                    {
                        var code = await userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);
                        await IdentityEndpoints.SendEmailAsync(user, code, EmailType.TwoFactorAuthenticationLogin, httpContextAccessor, config, emailSender);
                        return Results.Ok("2FA habilitado. Um código foi enviado por e-mail. Use o endpoint '/api/v1/identity/2fa/verify'.");
                    }

                    if (result.Succeeded)
                    {
                        var response = await IdentityEndpoints.CreateTokensAndCookies(user, userManager, jwtTokenService, config, httpContext);
                        #if DEBUG
                        return Results.Ok(response);
                        #else
                        return Results.Ok(new { message = "Login realizado com sucesso." });
                        #endif
                    }

                    return Results.BadRequest("Credenciais inválidas.");
                })
            .WithName("IdentityLogin")
            .WithSummary("Autentica um usuário e retorna tokens JWT.");
        }
    }
}
