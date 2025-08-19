using System.Net;
using System.Net.Mail;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace FocaAi.WebApi.Services;

public class MailosaurSmtpEmailSender(
    IConfiguration configuration,
    ILogger<MailosaurSmtpEmailSender> logger)
    : Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>, IEmailSender
{
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger _logger = logger;

    // Generic Identity (used by Identity API endpoints)
    public Task SendConfirmationLinkAsync(ExtendIdentityUser user, string email, string confirmationLink)
    {
        var subject = "FocaAi - Confirm your email";
        var text = $"Confirm your email by visiting: {confirmationLink}";
        var html = $"<p>Confirm your email by visiting:</p><p><a href=\"{confirmationLink}\">{confirmationLink}</a></p>";
        return SendAsync(email, subject, text, html);
    }

    public Task SendPasswordResetLinkAsync(ExtendIdentityUser user, string email, string resetLink)
    {
        var subject = "FocaAi - Password reset";
        var text = $"Reset your password by visiting: {resetLink}";
        var html = $"<p>Reset your password by visiting:</p><p><a href=\"{resetLink}\">{resetLink}</a></p>";
        return SendAsync(email, subject, text, html);
    }

    public Task SendPasswordResetCodeAsync(ExtendIdentityUser user, string email, string resetCode)
    {
        var subject = "FocaAi - Password reset code";
        var text = $"Your reset code is: {resetCode}";
        var html = $"<p>Your reset code is:</p><h2>{resetCode}</h2>";
        return SendAsync(email, subject, text, html);
    }

    // Identity.UI non-generic
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
        => SendAsync(email, subject, htmlMessage, htmlMessage);

    private async Task SendAsync(string toEmail, string subject, string text, string html)
    {
        var host = _configuration.GetValue<string>("Mailosaur:SmtpHost") ?? "smtp.mailosaur.net";
        var port = _configuration.GetValue<int?>("Mailosaur:SmtpPort") ?? 587;
        var user = _configuration.GetValue<string>("Mailosaur:SmtpUsername")
                   ?? _configuration.GetValue<string>("Mailosaur:ApiKey")
                   ?? throw new InvalidOperationException("Mailosaur SMTP username or API key not configured.");
        var pass = _configuration.GetValue<string>("Mailosaur:SmtpPassword")
                   ?? _configuration.GetValue<string>("Mailosaur:ApiKey")
                   ?? throw new InvalidOperationException("Mailosaur SMTP password or API key not configured.");

        var fromName = StringConfiguration.Email.DefaultFromName;
        var fromEmail = StringConfiguration.Email.DefaultFromEmail;
        var from = string.IsNullOrWhiteSpace(fromName) ? fromEmail : $"{fromName} <{fromEmail}>";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(fromEmail, fromName),
            Subject = subject,
            Body = html,
            IsBodyHtml = true
        };
        message.To.Add(toEmail);
        // Also include a plain-text alternate view
        if (!string.IsNullOrWhiteSpace(text))
        {
            var plainView = AlternateView.CreateAlternateViewFromString(text, null, "text/plain");
            message.AlternateViews.Add(plainView);
        }

        try
        {
            await client.SendMailAsync(message);
            _logger.LogInformation("Mailosaur SMTP email queued to {To}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mailosaur SMTP send failed");
            throw;
        }
    }
}

