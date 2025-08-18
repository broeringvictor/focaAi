using System.IdentityModel.Tokens.Jwt; // add for JwtRegisteredClaimNames
using System.Security.Claims;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.WebApi.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // added
using Microsoft.AspNetCore.Http; // added

namespace FocaAi.WebApi.Extensions;

public sealed class GoogleLoginRequest
{
    public string IdToken { get; set; } = string.Empty;
}

public sealed class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty; // added
    public UserProfile User { get; set; } = null!;
}

public sealed class UserProfile
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? PictureUrl { get; set; }
}

public static class IdentityContextExtension
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("api/v1/identity")
            .WithTags("Identity")
            .WithOpenApi();

        // Endpoints padrão do Identity (/register, /login, etc.)
        api.MapIdentityApi<User>();

        // Login via Google IdToken usando o serviço dedicado de JWT
        api.MapPost("/login/google", async (
            [FromBody] GoogleLoginRequest request,
            [FromServices] IJwtTokenService tokenService,
            [FromServices] UserManager<User> userManager,
            [FromServices] ILogger<Program> logger,
            HttpContext httpContext) => // added
        {
            if (string.IsNullOrWhiteSpace(request.IdToken))
            {
                return Results.BadRequest(new { Message = "O IdToken é obrigatório." });
            }

            var googleClientId = StringConfiguration.Google.ClientId;
            if (string.IsNullOrWhiteSpace(googleClientId))
            {
                logger.LogError("Google ClientId não está configurado.");
                return Results.StatusCode(StatusCodes.Status500InternalServerError);
            }

            GoogleJsonWebSignature.Payload payload;
            try
            {
                var validationSettings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { googleClientId }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, validationSettings);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Falha na validação do Google IdToken.");
                return Results.Unauthorized();
            }

            // Rejeita tokens sem email ou sem verificação de email
            if (string.IsNullOrWhiteSpace(payload.Email))
                return Results.BadRequest(new { Message = "O token do Google não contém um e-mail válido." });
            if (!payload.EmailVerified)
                return Results.Unauthorized();

            // Busca o usuário pelo login externo (Google)
            var loginInfo = new UserLoginInfo("Google", payload.Subject, "Google");
            var user = await userManager.FindByLoginAsync(loginInfo.LoginProvider, loginInfo.ProviderKey);

            if (user == null)
            {
                // Tenta localizar por e-mail
                user = await userManager.FindByEmailAsync(payload.Email);

                if (user == null)
                {
                    // Cria um novo usuário
                    user = new User
                    {
                        UserName = payload.Email,
                        Email = payload.Email,
                        EmailConfirmed = payload.EmailVerified,
                        FullName = payload.Name ?? string.Empty,
                        PictureUrl = payload.Picture
                    };

                    var createUserResult = await userManager.CreateAsync(user);
                    if (!createUserResult.Succeeded)
                        return Results.BadRequest(createUserResult.Errors);

                    // Claims básicas
                    await userManager.AddClaimAsync(user, new Claim(ClaimTypes.Name, user.FullName ?? user.UserName ?? string.Empty));
                    if (!string.IsNullOrEmpty(user.PictureUrl))
                        await userManager.AddClaimAsync(user, new Claim("urn:google:picture", user.PictureUrl));
                }

                // Vincula o login do Google
                var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
                if (!addLoginResult.Succeeded)
                    return Results.BadRequest(addLoginResult.Errors);
            }
            else
            {
                // Sincroniza dados do perfil a cada login
                var needUpdate = false;
                if (!string.IsNullOrWhiteSpace(payload.Name) && payload.Name != user.FullName)
                {
                    user.FullName = payload.Name;
                    needUpdate = true;
                }
                if (!string.IsNullOrWhiteSpace(payload.Picture) && payload.Picture != user.PictureUrl)
                {
                    user.PictureUrl = payload.Picture;
                    needUpdate = true;
                }
                if (!user.EmailConfirmed && payload.EmailVerified)
                {
                    user.EmailConfirmed = true;
                    needUpdate = true;
                }
                if (needUpdate)
                    await userManager.UpdateAsync(user);
            }

            var userClaims = await userManager.GetClaimsAsync(user);
            var claimsForToken = new List<Claim>(userClaims) { new("amr", "google") };

            var accessToken = tokenService.CreateToken(user, claimsForToken);
            var refreshToken = tokenService.CreateRefreshToken(user, claimsForToken);

            // Compute expirations from tokens (fallbacks if parsing fails)
            var handler = new JwtSecurityTokenHandler();
            DateTimeOffset? accessExpires = null;
            DateTimeOffset? refreshExpires = null;
            try
            {
                var jwtAccess = handler.ReadJwtToken(accessToken);
                var expAccessRaw = jwtAccess.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp || c.Type == "exp")?.Value;
                if (long.TryParse(expAccessRaw, out var expAccessSeconds))
                    accessExpires = DateTimeOffset.FromUnixTimeSeconds(expAccessSeconds);

                var jwtRefresh = handler.ReadJwtToken(refreshToken);
                var expRefreshRaw = jwtRefresh.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp || c.Type == "exp")?.Value;
                if (long.TryParse(expRefreshRaw, out var expRefreshSeconds))
                    refreshExpires = DateTimeOffset.FromUnixTimeSeconds(expRefreshSeconds);
            }
            catch
            {
                accessExpires = DateTimeOffset.UtcNow.AddHours(8);
                refreshExpires = DateTimeOffset.UtcNow.AddDays(30);
            }

            // Set HttpOnly cookies (secure by default)
            httpContext.Response.Cookies.Append("access_token", accessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = accessExpires
            });
            httpContext.Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = refreshExpires
            });

            var userProfile = new UserProfile
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Name = string.IsNullOrWhiteSpace(user.FullName) ? (user.UserName ?? string.Empty) : user.FullName,
                PictureUrl = user.PictureUrl
            };

            // Return message and metadata; tokens are stored in HttpOnly cookies
            return Results.Ok(new
            {
                Message = "Authenticated with Google. Tokens set as HttpOnly cookies.",
                User = userProfile,
                AccessTokenExpiresAtUtc = accessExpires?.UtcDateTime,
                RefreshTokenExpiresAtUtc = refreshExpires?.UtcDateTime
            });
        })
        .Produces(StatusCodes.Status200OK) // updated: returning metadata instead of AuthResponse
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .WithSummary("Realiza o login/registro com Google IdToken e define cookies HttpOnly para os tokens.");

        // New: validate current JWT (returns 401 if invalid/expired)
        api.MapGet("/token/validate", (HttpContext httpContext) =>
        {
            var user = httpContext.User;
            if (user?.Identity is not { IsAuthenticated: true })
                return Results.Unauthorized();

            var now = DateTimeOffset.UtcNow;

            var expRaw = user.FindFirstValue(JwtRegisteredClaimNames.Exp) ?? user.FindFirst("exp")?.Value;
            DateTimeOffset? exp = null;
            if (long.TryParse(expRaw, out var expSeconds))
                exp = DateTimeOffset.FromUnixTimeSeconds(expSeconds);

            // Do not accept refresh tokens as valid for API access
            var tokenType = user.FindFirst("type")?.Value;
            if (string.Equals(tokenType, "refresh", StringComparison.OrdinalIgnoreCase))
                return Results.Unauthorized();

            return Results.Ok(new
            {
                isValid = true,
                subject = user.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? user.FindFirstValue(ClaimTypes.NameIdentifier),
                email = user.FindFirstValue(JwtRegisteredClaimNames.Email) ?? user.FindFirstValue(ClaimTypes.Email),
                amr = user.FindFirst("amr")?.Value,
                expiresAtUtc = exp?.UtcDateTime,
                nowUtc = now.UtcDateTime,
                remainingSeconds = exp.HasValue ? Math.Max(0, (long)(exp.Value - now).TotalSeconds) : (long?)null
            });
        })
        .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = "JwtBearer" }) // force JWT only
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .WithSummary("Verifica se o JWT atual ainda está válido.");

        return app;
    }
}
