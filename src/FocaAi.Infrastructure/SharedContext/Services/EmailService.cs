// FocaAi.Infrastructure/SharedContext/Services/EmailService.cs

using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;

// ... outras importações

namespace FocaAi.Infrastructure.SharedContext.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEmailSender _emailSender;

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
        // TODA A LÓGICA DO SEU MÉTODO ESTÁTICO VEM PARA CÁ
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

        string subject = "";
        string message = "";

        switch (request.EmailType)
        {
            case EmailType.ConfirmationEmail:
            {
                var baseUrl = MakeAbsolute(_config["EnvironmentConfirmApiUrl"]);
                var link = QueryHelpers.AddQueryString(baseUrl, "userName", request.User.UserName!);
                link = QueryHelpers.AddQueryString(link, "token", request.Token);
                subject = "Confirme seu E-mail";
                message = $"Olá {request.User.FullName}, por favor confirme seu e-mail clicando neste link: {link}";
                break;
            }
            
            case EmailType.TwoFactorAuthenticationLogin:
            {
                subject = "Seu código de 2FA";
                message = $"Olá {request.User.FullName}, seu código de autenticação é: {request.Token}";
                break;
            }
        }

        if (!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(message))
            await _emailSender.SendEmailAsync(request.User.Email!, subject, message);
    }
}