using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using FocaAi.Infrastructure.IdentityContext.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;

namespace FocaAi.Infrastructure.SharedContext.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly IEmailSender _emailSender;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public EmailService(
        IConfiguration config,
        IHttpContextAccessor httpContextAccessor,
        IEmailSender emailSender)
    {
        _config = config;
        _httpContextAccessor = httpContextAccessor;
        _emailSender = emailSender;
    }

    public async Task SendTransactionalEmailAsync(EmailRequest request)
    {
        var http = _httpContextAccessor.HttpContext;
        var baseDomain = http is not null
            ? $"{http.Request.Scheme}://{http.Request.Host}"
            : _config["App:PublicBaseUrl"] ?? "https://localhost";

        string MakeAbsolute(string? pathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(pathOrUrl)) return baseDomain;
            if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out var abs)) return abs.ToString();
            return baseDomain + (pathOrUrl.StartsWith("/") ? pathOrUrl : "/" + pathOrUrl);
        }

        var subject = "";
        var message = "";

        // --- LÓGICA ATUALIZADA PARA USAR SEMPRE OS TEMPLATES DO .RESX ---
        switch (request.EmailType)
        {
            case EmailType.ConfirmationEmail:
            {
                // Preferir link do Frontend: {WebApp:DefaultUrl}/confirmar-email/{email}/{code}
                var webAppBase = _config["WebApp:DefaultUrl"] ?? "http://localhost:3000/";
                var frontendBase = MakeAbsolute(webAppBase).TrimEnd('/');

                var email = Uri.EscapeDataString(request.User.UserName!);
                var code = Uri.EscapeDataString(request.Token);
                var link = $"{frontendBase}/confirmar-email/{email}/{code}";

                // Fallback: se por qualquer motivo ficar vazio, usa URL da API com querystring
                if (string.IsNullOrWhiteSpace(link))
                {
                    var apiBaseUrl = MakeAbsolute(_config["EnvironmentConfirmApiUrl"]);
                    link = QueryHelpers.AddQueryString(apiBaseUrl, "userName", request.User.UserName!);
                    link = QueryHelpers.AddQueryString(link, "token", request.Token);
                }

                subject = "Confirme seu E-mail";
                message = string.Format(ApplicationText.ConfirmEmailTemplate, request.User.FullName, link);
                break;
            }
            case EmailType.PasswordReset:
            {
                subject = "Redefinição de Senha";
                message = string.Format(ApplicationText.ResetPasswordTemplate, request.User.FullName, request.Token);
                break;
            }
            case EmailType.TwoFactorAuthenticationLogin:
            {
                subject = "Seu código de 2FA";
                message = string.Format(ApplicationText.TwoFactorAuthenticationTemplate, request.User.FullName,
                    request.Token);
                break;
            }
            case EmailType.TwoFactorAuthenticationEnabled:
            {
                subject = "2FA Habilitado";
                message = string.Format(ApplicationText.EnableTwoFactorAuthenticationTemplate, request.User.FullName);
                break;
            }
            case EmailType.TwoFactorAuthenticationDisabled:
            {
                subject = "2FA Desabilitado";
                message = string.Format(ApplicationText.DisableTwoFactorAuthenticationTemplate, request.User.FullName);
                break;
            }
            case EmailType.UnlocKAccountRequested:
            {
                var baseUrl = MakeAbsolute(_config["EnvironmentUnlockVerifyApiUrl"]);
                var link = QueryHelpers.AddQueryString(baseUrl, "userName", request.User.UserName!);
                link = QueryHelpers.AddQueryString(link, "token", request.Token);
                subject = "Solicitação de Desbloqueio de Conta";
                message = string.Format(ApplicationText.UnlockAccountTemplate, request.User.FullName, link);
                break;
            }
            case EmailType.DetailsUpdated:
            {
                subject = "Dados da Conta Atualizados";
                message = string.Format(ApplicationText.UserDetailsUpdatedTemplate, request.User.FullName);
                break;
            }
            case EmailType.AccountLocked:
            {
                subject = "Conta Bloqueada";
                message = string.Format(ApplicationText.LockoutTemplate, request.User.FullName);
                break;
            }
            case EmailType.AdminUnlockAccount:
            {
                subject = "Conta Desbloqueada";
                message = string.Format(ApplicationText.AdminUnlockedTemplate, request.User.FullName);
                break;
            }
        }

        if (!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(message))
            await _emailSender.SendEmailAsync(request.User.Email!, subject, message);
    }
}