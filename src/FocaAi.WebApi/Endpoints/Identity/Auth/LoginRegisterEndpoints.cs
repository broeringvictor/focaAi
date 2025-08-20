using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;

namespace FocaAi.WebApi.Endpoints.Identity.Auth
{
    public static partial class IdentityEndpoints
    {
        // DTOs
        public record UserNameDto(string UserName);
        public record VerifyPasswordResetDto(string Token, string NewPassword, string OldPassword);
        public record Verify2FaDto(string UserName, string VerificationCode);

        #region Private Helpers (unchanged)

        public static async Task<RefrashTokenResponse> CreateTokensAndCookies(
            ExtendIdentityUser user,
            UserManager<ExtendIdentityUser> userManager,
            IJwtTokenService jwtTokenService,
            IConfiguration config,
            HttpContext httpContext)
        {
            var roles = await userManager.GetRolesAsync(user);
            var jwtExpireMins = config.GetValue<int>("Jwt:JWT_TOKEN_EXPIRE_MINS", 30);
            var refreshExpireDays = config.GetValue<int>("Jwt:REFRESH_TOKEN_EXPIRE_DAYS", 7);

            var response = new RefrashTokenResponse
            {
                IsStatus = true,
                JwtToken = jwtTokenService.GenerateJwtToken(user, roles, jwtExpireMins),
                JwtRefreshToken = jwtTokenService.GenerateRefreshToken(),
                JwtTokenExpire = DateTime.UtcNow.AddMinutes(jwtExpireMins),
                JwtRefreshTokenExpire = DateTime.UtcNow.AddDays(refreshExpireDays)
            };

            user.RefreshToken = response.JwtRefreshToken;
            user.RefreshTokenExpiry = response.JwtRefreshTokenExpire;
            await userManager.UpdateAsync(user);

            var jwtCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = response.JwtTokenExpire
            };
            var refreshCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = response.JwtRefreshTokenExpire
            };

            httpContext.Response.Cookies.Append("jwtToken", response.JwtToken, jwtCookieOptions);
            httpContext.Response.Cookies.Append("jwtRefreshToken", response.JwtRefreshToken, refreshCookieOptions);

            return response;
        }

        public static async Task SendEmailAsync(
            ExtendIdentityUser user,
            string token,
            EmailType emailType,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration config,
            IEmailSender emailSender)
        {
            // Build a reliable base URL (fallback when HttpContext is null or background job)
            var http = httpContextAccessor.HttpContext;
            var baseDomain = http is not null
                ? $"{http.Request.Scheme}://{http.Request.Host}"
                : config["App:PublicBaseUrl"] ?? config["PublicBaseUrl"] ?? config["BaseUrl"] ?? "https://localhost";

            // Helper to ensure absolute URL when config provides a relative path
            string MakeAbsolute(string? pathOrUrl)
            {
                if (string.IsNullOrWhiteSpace(pathOrUrl)) return baseDomain;
                if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out var abs)) return abs.ToString();
                if (!pathOrUrl.StartsWith("/")) pathOrUrl = "/" + pathOrUrl;
                return baseDomain + pathOrUrl;
            }

            string subject = "";
            string message = "";

            switch (emailType)
            {
                case EmailType.ConfirmationEmail:
                {
                    var baseUrl = MakeAbsolute(config["EnvironmentConfirmApiUrl"]);
                    var confirmationLink = QueryHelpers.AddQueryString(baseUrl, new Dictionary<string, string?>
                    {
                        ["userName"] = user.UserName,
                        ["token"] = token
                    });
                    subject = "Confirme seu E-mail";
                    message = $"Olá {user.FullName}, por favor confirme seu e-mail clicando neste link: {confirmationLink}";
                    break;
                }
                case EmailType.PasswordReset:
                {
                    subject = "Redefinição de Senha";
                    // Do not URL-encode in plain text email body
                    message = $"Olá {user.FullName}, utilize este token para redefinir sua senha: {token}";
                    break;
                }
                case EmailType.TwoFactorAuthenticationLogin:
                {
                    subject = "Seu código de 2FA";
                    // Do not URL-encode the code shown to the user
                    message = $"Olá {user.FullName}, seu código de autenticação é: {token}";
                    break;
                }
                case EmailType.TwoFactorAuthenticationEnabled:
                {
                    subject = "2FA Habilitado";
                    message = $"Olá {user.FullName}, a autenticação de dois fatores foi habilitada em sua conta.";
                    break;
                }
                case EmailType.TwoFactorAuthenticationDisabled:
                {
                    subject = "2FA Desabilitado";
                    message = $"Olá {user.FullName}, a autenticação de dois fatores foi desabilitada em sua conta.";
                    break;
                }
                case EmailType.UnlocKAccountRequested:
                {
                    var baseUrl = MakeAbsolute(config["EnvironmentUnlockVerifyApiUrl"]);
                    var unlockLink = QueryHelpers.AddQueryString(baseUrl, new Dictionary<string, string?>
                    {
                        ["userName"] = user.UserName,
                        ["token"] = token
                    });
                    subject = "Solicitação de Desbloqueio de Conta";
                    message = $"Olá {user.FullName}, para desbloquear sua conta clique neste link: {unlockLink}";
                    break;
                }
                case EmailType.DetailsUpdated:
                {
                    subject = "Dados da Conta Atualizados";
                    message = $"Olá {user.FullName}, os detalhes da sua conta foram atualizados com sucesso.";
                    break;
                }
                case EmailType.AccountLocked:
                {
                    subject = "Conta Bloqueada";
                    message = $"Olá {user.FullName}, sua conta foi bloqueada. Se não foi você, contate o suporte.";
                    break;
                }
                case EmailType.AdminUnlockAccount:
                {
                    subject = "Conta Desbloqueada";
                    message = $"Olá {user.FullName}, sua conta foi desbloqueada por um administrador.";
                    break;
                }
            }

            if (!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(message))
                await emailSender.SendEmailAsync(user.Email!, subject, message);
        }
        #endregion
    }

    // Backwards-compatibility shim
    [Obsolete("Use IdentityEndpoints.MapIdentityApiV1(this IEndpointRouteBuilder routes)")]
    public static class LoginRegisterEndpoints
    {
        public static void MapLoginRegisterEndpoints(this IEndpointRouteBuilder routes)
        {
            routes.MapIdentityApiV1();
        }
    }
}
