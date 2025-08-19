using System.Security.Claims;
using Ardalis.GuardClauses;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Requests;
using FocaAi.Domain.IdentityContext.UseCases.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.Extensions.Options;

namespace FocaAi.WebApi.Endpoints.Auth
{
    public static class LoginRegisterEndpoints
    {
        // DTO simples para receber o username no corpo da requisição
        public record UserNameDto(string UserName);
        // DTOs adicionais para endpoints faltantes
        public record VerifyPasswordResetDto(string Token, string NewPassword, string OldPassword);
        public record Verify2FaDto(string UserName, string VerificationCode);

        public static void MapLoginRegisterEndpoints(this IEndpointRouteBuilder routes)
        {
            var loginRegisterGroup = routes.MapGroup("loginGroup").WithOpenApi();

            // POST: /loginGroup/RegisterAsync
            loginRegisterGroup.MapPost("/RegisterAsync",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromBody] RegisterUserModel registerModel,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] RoleManager<IdentityRole<long>> roleManager,
                    [FromServices] IOptions<IdentityOptions> identityOptions,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IConfiguration config,
                    [FromServices] IHttpContextAccessor httpContextAccessor) =>
                {
                    var userByEmail = await userManager.FindByEmailAsync(registerModel.Email);
                    var userByName = await userManager.FindByNameAsync(registerModel.UserName);
                    if (userByEmail != null || userByName != null)
                    {
                        return TypedResults.BadRequest($"Usuário ou e-mail já existe.");
                    }

                    var identityUser = new ExtendIdentityUser
                    {
                        UserName = registerModel.UserName,
                        Email = registerModel.Email,
                        FullName = registerModel.FullName,
                        EmailConfirmed = !identityOptions.Value.SignIn.RequireConfirmedEmail
                    };

                    var result = await userManager.CreateAsync(identityUser, registerModel.Password);
                    if (!result.Succeeded)
                    {
                        return TypedResults.BadRequest(string.Join("\n", result.Errors.Select(e => e.Description)));
                    }

                    // Ensure default role exists before assignment
                    const string defaultRole = "User";
                    if (!await roleManager.RoleExistsAsync(defaultRole))
                    {
                        await roleManager.CreateAsync(new IdentityRole<long>(defaultRole));
                    }
                    await userManager.AddToRoleAsync(identityUser, defaultRole);

                    if (identityOptions.Value.SignIn.RequireConfirmedEmail)
                    {
                        var token = await userManager.GenerateEmailConfirmationTokenAsync(identityUser);
                        await SendEmailAsync(identityUser, token, EmailType.ConfirmationEmail, httpContextAccessor, config, emailSender);
                        return TypedResults.Ok("Usuário registrado com sucesso. Um e-mail de confirmação foi enviado.");
                    }

                    return TypedResults.Ok("Usuário registrado com sucesso.");
                })
              .WithName("RegisterAsync")
              .WithSummary("Registra um novo usuário.");

            // POST: /loginGroup/LoginAsync
            loginRegisterGroup.MapPost("/LoginAsync",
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
                    {
                        return Results.BadRequest("Credenciais inválidas.");
                    }

                    if (identityOptions.Value.SignIn.RequireConfirmedEmail && !await userManager.IsEmailConfirmedAsync(user))
                    {
                        return Results.BadRequest("E-mail ainda não confirmado.");
                    }

                    var result = await signInManager.PasswordSignInAsync(user, loginModel.Password, loginModel.IsPersistent, lockoutOnFailure: true);

                    // Handle lockout and not-allowed
                    if (result.IsLockedOut || result.IsNotAllowed)
                    {
                        var lockoutMins = identityOptions.Value.Lockout.DefaultLockoutTimeSpan.TotalMinutes;
                        var msg = result.IsLockedOut
                            ? $"Conta bloqueada. Tente novamente em {lockoutMins} minutos."
                            : "Login não permitido. Contate o administrador.";
                        return Results.BadRequest(msg);
                    }

                    // Handle 2FA required
                    if (result.RequiresTwoFactor)
                    {
                        var code = await userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);
                        await SendEmailAsync(user, code, EmailType.TwoFactorAuthenticationLogin, httpContextAccessor, config, emailSender);
                        return Results.Ok("2FA habilitado. Um código foi enviado por e-mail. Use o endpoint '/loginGroup/Verify2FactorAuthenticationAsync'.");
                    }

                    if (result.Succeeded)
                    {
                        var response = await CreateTokensAndCookies(user, userManager, jwtTokenService, config, httpContext);
                        #if DEBUG
                        return Results.Ok(response);
                        #else
                        return Results.Ok(new { message = "Login realizado com sucesso." });
                        #endif
                    }

                    return Results.BadRequest("Credenciais inválidas.");
                })
            .WithName("LoginAsync")
            .WithSummary("Autentica um usuário e retorna tokens JWT.");
            
            // POST: /loginGroup/LogoutAsync
            loginRegisterGroup.MapPost("/LogoutAsync",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromServices] SignInManager<ExtendIdentityUser> signInManager,
                    HttpContext context) =>
                {
                    await signInManager.SignOutAsync();
                    context.Response.Cookies.Delete("jwtToken");
                    context.Response.Cookies.Delete("jwtRefreshToken");
                    return TypedResults.Ok("Logout realizado com sucesso.");
                })
            .WithName("LogoutAsync")
            .RequireAuthorization()
            .WithSummary("Realiza o logout do usuário.");

            // GET: /loginGroup/ConfirmRegisteredEmailAsync
            loginRegisterGroup.MapGet("/ConfirmRegisteredEmailAsync",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] UserManager<ExtendIdentityUser> userManager) =>
                {
                    if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(token))
                        return TypedResults.BadRequest("Nome de usuário e token são obrigatórios.");

                    var user = await userManager.FindByNameAsync(userName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    var result = await userManager.ConfirmEmailAsync(user, token);
                    if (result.Succeeded)
                        return TypedResults.Ok("E-mail confirmado com sucesso. Você já pode fazer o login.");

                    return TypedResults.BadRequest($"Falha ao confirmar o e-mail: {string.Join("\n", result.Errors.Select(e => e.Description))}");
                })
            .WithName("ConfirmRegisteredEmailAsync")
            .WithSummary("Confirma o e-mail de um novo usuário.");

            // POST: /loginGroup/ResendConfirmationEmailAsync
            loginRegisterGroup.MapPost("/ResendConfirmationEmailAsync",
                async Task<Results<Ok<string>, BadRequest<string>>> (
                    [FromBody] UserNameDto dto,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IConfiguration config,
                    [FromServices] IHttpContextAccessor httpContextAccessor) =>
                {
                    var user = await userManager.FindByNameAsync(dto.UserName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    if (user.EmailConfirmed)
                        return TypedResults.BadRequest("Este e-mail já foi confirmado.");

                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    await SendEmailAsync(user, token, EmailType.ConfirmationEmail, httpContextAccessor, config, emailSender);
                    
                    return TypedResults.Ok("Um novo e-mail de confirmação foi enviado.");
                })
            .WithName("ResendConfirmationEmailAsync")
            .WithSummary("Reenvia o e-mail de confirmação.");

            // PUT: /loginGroup/UpdateUserDetailsAsync
            loginRegisterGroup.MapPut("/UpdateUserDetailsAsync",
                async Task<Results<Ok<RefrashTokenResponse>, BadRequest<string>>> (
                    [FromBody] RegisterUserModel userUpdateDetails,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IJwtTokenService jwtTokenService,
                    [FromServices] IConfiguration config,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    HttpContext context) =>
                {
                    var userName = context.User.Identity?.Name;
                    if (userName is null)
                        return TypedResults.BadRequest("Usuário não autenticado.");

                    var user = await userManager.FindByNameAsync(userName);
                    if (user is null)
                        return TypedResults.BadRequest("Usuário não encontrado.");

                    user.FullName = userUpdateDetails.FullName;
                    user.Email = userUpdateDetails.Email; // O Identity lida com a lógica de confirmação se o e-mail mudar.
                    
                    var result = await userManager.UpdateAsync(user);
                    if(!result.Succeeded)
                        return TypedResults.BadRequest("Falha ao atualizar o usuário.");

                    // Notify user, then issue new tokens and cookies
                    await SendEmailAsync(user, string.Empty, EmailType.DetailsUpdated, httpContextAccessor, config, emailSender);

                    var response = await CreateTokensAndCookies(user, userManager, jwtTokenService, config, context);
                    response.Message = "Detalhes atualizados com sucesso.";
                    return TypedResults.Ok(response);
                })
            .RequireAuthorization()
            .WithName("UpdateUserDetailsAsync")
            .WithSummary("Atualiza os detalhes do usuário.");

            // GET: /loginGroup/ViewUserDetailsAsync
            loginRegisterGroup.MapGet("/ViewUserDetailsAsync",
                async Task<Results<Ok<string>, NotFound<string>>>(
                    ClaimsPrincipal claimsPrincipal,
                    [FromServices] UserManager<ExtendIdentityUser> userManager) =>
                {
                    var user = await userManager.GetUserAsync(claimsPrincipal);
                    if (user is null)
                        return TypedResults.NotFound("Usuário não encontrado ou não autenticado.");

                    var roles = await userManager.GetRolesAsync(user);
                    var userDetails = new StringBuilder()
                        .AppendLine($"Nome de Usuário: {user.UserName}")
                        .AppendLine($"Nome Completo: {user.FullName}")
                        .AppendLine($"Email: {user.Email}")
                        .AppendLine($"Perfis: {string.Join(", ", roles)}")
                        .ToString();

                    return TypedResults.Ok(userDetails);
                })
            .RequireAuthorization()
            .WithName("ViewUserDetailsAsync")
            .WithSummary("Visualiza os detalhes de um usuário.");

            // POST: /loginGroup/RefreshTokenAsync
            loginRegisterGroup.MapPost("/RefreshTokenAsync",
                async (
                    [FromServices] IAuthService authService,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    var refresh = context.Request.Cookies["jwtRefreshToken"];
                    if (string.IsNullOrWhiteSpace(jwt) || string.IsNullOrWhiteSpace(refresh))
                        return Results.BadRequest("Tokens não encontrados nos cookies.");

                    var resp = await authService.RefreshTokenAsync(jwt, refresh);
                    return resp.IsStatus ? Results.Ok(resp) : Results.BadRequest(resp.Message);
                })
            .WithName("LoginGroup.RefreshTokenAsync") // renamed to avoid name clash with tokenGroup
            .WithSummary("Atualiza o JWT usando o Refresh Token.");

            // POST: /loginGroup/RevokeTokenLogoutAsync
            loginRegisterGroup.MapPost("/RevokeTokenLogoutAsync",
                async (
                    [FromServices] IAuthService authService,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var resp = await authService.RevokeTokenLogoutAsync(jwt);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("LoginGroup.RevokeTokenLogoutAsync") // renamed to avoid name clash with tokenGroup
            .WithSummary("Revoga o JWT atual e efetua logout.");

            // POST: /loginGroup/RequestPasswordResetAsync
            loginRegisterGroup.MapPost("/RequestPasswordResetAsync",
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
            .RequireAuthorization()
            .WithName("LoginGroup.RequestPasswordResetAsync") // renamed to avoid name clash
            .WithSummary("Solicita o reset de senha do usuário autenticado.");

            // POST: /loginGroup/VerifyPasswordResetAsync
            loginRegisterGroup.MapPost("/VerifyPasswordResetAsync",
                async (
                    [FromBody] VerifyPasswordResetDto dto,
                    [FromServices] IAuthService authService,
                    HttpContext context) =>
                {
                    var jwt = context.Request.Cookies["jwtToken"];
                    if (string.IsNullOrWhiteSpace(jwt))
                        return Results.BadRequest("JWT não encontrado nos cookies.");

                    var resp = await authService.VerifyPasswordResetAsync(jwt, dto.Token, dto.NewPassword, dto.OldPassword);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .RequireAuthorization()
            .WithName("LoginGroup.VerifyPasswordResetAsync") // renamed to avoid name clash
            .WithSummary("Confirma o reset de senha com o token enviado ao usuário.");

            // POST: /loginGroup/Enable2FactorAuthenticationForUserAsync
            loginRegisterGroup.MapPost("/Enable2FactorAuthenticationForUserAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Enable2FactorAuthenticationForUserAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Enable2FactorAuthenticationForUserAsync")
            .WithSummary("Envia o código e inicia a habilitação do 2FA por e-mail.");

            // POST: /loginGroup/Verify2FactorAuthenticationAsync
            loginRegisterGroup.MapPost("/Verify2FactorAuthenticationAsync",
                async (
                    [FromBody] Verify2FaDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Verify2FactorAuthenticationAsync(dto.UserName, dto.VerificationCode);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Verify2FactorAuthenticationAsync")
            .WithSummary("Verifica o código e habilita o 2FA para o usuário.");

            // POST: /loginGroup/Disable2FactorAuthenticationForUserAsync
            loginRegisterGroup.MapPost("/Disable2FactorAuthenticationForUserAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.Disable2FactorAuthenticationForUserAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("Disable2FactorAuthenticationForUserAsync")
            .WithSummary("Desabilita o 2FA para o usuário.");

            // POST: /loginGroup/LockAccountAsync
            loginRegisterGroup.MapPost("/LockAccountAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.LockAccountAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .RequireAuthorization()
            .WithName("LockAccountAsync")
            .WithSummary("Bloqueia a conta de um usuário.");

            // POST: /loginGroup/RequestUnlockAsync
            loginRegisterGroup.MapPost("/RequestUnlockAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.RequestUnlockAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("RequestUnlockAsync")
            .WithSummary("Solicita o desbloqueio de conta por e-mail.");

            // GET: /loginGroup/UnlockAccountVerifiedByEmailAsync
            loginRegisterGroup.MapGet("/UnlockAccountVerifiedByEmailAsync",
                async (
                    [FromQuery] string userName,
                    [FromQuery] string token,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.UnlockAccountVerifiedByEmailAsync(userName, token);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("UnlockAccountVerifiedByEmailAsync")
            .WithSummary("Desbloqueia a conta via link/token recebido por e-mail.");

            // POST: /loginGroup/UnlockAccountVerifiedByAdminAsync
            loginRegisterGroup.MapPost("/UnlockAccountVerifiedByAdminAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.UnlockAccountVerifiedByAdminAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .RequireAuthorization()
            .WithName("UnlockAccountVerifiedByAdminAsync")
            .WithSummary("Desbloqueia a conta manualmente (admin).");

            // POST: /loginGroup/RequestConfirmationEmailAsync (alias do reenvio)
            loginRegisterGroup.MapPost("/RequestConfirmationEmailAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] IAuthService authService) =>
                {
                    var resp = await authService.RequestConfirmationEmailAsync(dto.UserName);
                    return resp.IsStatus ? Results.Ok(resp.Message) : Results.BadRequest(resp.Message);
                })
            .WithName("RequestConfirmationEmailAsync")
            .WithSummary("Solicita novo e-mail de confirmação (alias).");

            // POST: /loginGroup/Request2FACodeAsync
            // Fix: remove dependency on IAuthService.Request2FACodeAsync, generate and email the code here
            loginRegisterGroup.MapPost("/Request2FACodeAsync",
                async (
                    [FromBody] UserNameDto dto,
                    [FromServices] UserManager<ExtendIdentityUser> userManager,
                    [FromServices] IEmailSender emailSender,
                    [FromServices] IHttpContextAccessor httpContextAccessor,
                    [FromServices] IConfiguration config,
                    [FromServices] IOptions<IdentityOptions> identityOptions) =>
                {
                    var user = await userManager.FindByNameAsync(dto.UserName);
                    if (user is null)
                        return Results.BadRequest("Usuário não encontrado.");

                    // Verifica se o provedor de 2FA por e-mail está disponível
                    var providers = await userManager.GetValidTwoFactorProvidersAsync(user);
                    if (!providers.Contains(TokenOptions.DefaultEmailProvider))
                        return Results.BadRequest("Provedor de 2FA por e-mail não está configurado para este usuário.");

                    // Gera o código e envia por e-mail (compatível com AWS SES via IEmailSender)
                    var code = await userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);
                    await SendEmailAsync(user, code, EmailType.TwoFactorAuthenticationLogin, httpContextAccessor, config, emailSender);

                    return Results.Ok("Código 2FA enviado por e-mail.");
                })
            .WithName("Request2FACodeAsync")
            .WithSummary("Solicita o reenvio do código de 2FA por e-mail.");
        }

        #region Private Helpers

        private static async Task<RefrashTokenResponse> CreateTokensAndCookies(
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

            // Fix: do not use 'with' on CookieOptions (not a record/struct)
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

        private static async Task SendEmailAsync(
            ExtendIdentityUser user,
            string token,
            EmailType emailType,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration config,
            IEmailSender emailSender)
        {
            var domain = $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}";
            var encodedToken = Uri.EscapeDataString(token ?? string.Empty);
            string subject = "";
            string message = "";

            switch (emailType)
            {
                case EmailType.ConfirmationEmail:
                {
                    var confirmationLink = $"{domain}{config["EnvironmentConfirmApiUrl"]}{user.UserName}&token={encodedToken}";
                    subject = "Confirme seu E-mail";
                    message = $"Olá {user.FullName}, por favor confirme seu e-mail clicando neste link: {confirmationLink}";
                    break;
                }
                case EmailType.PasswordReset:
                {
                    subject = "Redefinição de Senha";
                    message = $"Olá {user.FullName}, utilize este token para redefinir sua senha: {encodedToken}";
                    break;
                }
                case EmailType.TwoFactorAuthenticationLogin:
                {
                    subject = "Seu código de 2FA";
                    message = $"Olá {user.FullName}, seu código de autenticação é: {encodedToken}";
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
                    var unlockLink = $"{domain}{config["EnvironmentUnlockVerifyApiUrl"]}{user.UserName}&token={encodedToken}";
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

            if(!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(message))
            {
                // IEmailSender should be implemented using AWS SES in DI.
                await emailSender.SendEmailAsync(user.Email!, subject, message);
            }
        }

        #endregion
    }
}

