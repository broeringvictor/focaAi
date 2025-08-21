using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace FocaAi.WebApi.Services;

public class SesEmailSender(
    IAmazonSimpleEmailService ses,
    ILogger<SesEmailSender> logger)
    : IEmailSender<ExtendIdentityUser>, IEmailSender
{
    // Identity.UI non-generic (compatible with docs pattern)
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Simple plain-text fallback reusing HTML, or strip tags if desired.
        await SendAsync(email, subject, htmlMessage, htmlMessage);
    }

    // Generic Identity (used by Identity API endpoints)
    public async Task SendConfirmationLinkAsync(ExtendIdentityUser extendIdentityUser, string email,
        string confirmationLink)
    {
        var subject = "FocaAi - Confirme seu e-mail";
        var text = $"Confirme seu e-mail acessando: {confirmationLink}";
        var html = $"<p>Confirme seu e-mail acessando:</p><p><a href=\"{confirmationLink}\">{confirmationLink}</a></p>";
        await SendAsync(email, subject, text, html);
    }

    public async Task SendPasswordResetLinkAsync(ExtendIdentityUser extendIdentityUser, string email, string resetLink)
    {
        var subject = "FocaAi - Redefinição de senha";
        var text = $"Redefina sua senha acessando: {resetLink}";
        var html = $"<p>Redefina sua senha acessando:</p><p><a href=\"{resetLink}\">{resetLink}</a></p>";
        await SendAsync(email, subject, text, html);
    }

    public async Task SendPasswordResetCodeAsync(ExtendIdentityUser extendIdentityUser, string email, string resetCode)
    {
        var subject = "FocaAi - Código de redefinição de senha";
        var text = $"Seu código de redefinição é: {resetCode}";
        var html = $"<p>Seu código de redefinição é:</p><h2>{resetCode}</h2>";
        await SendAsync(email, subject, text, html);
    }

    private async Task SendAsync(string toEmail, string subject, string text, string html)
    {
        try
        {
            var fromName = StringConfiguration.Email.DefaultFromName;
            var fromEmail = StringConfiguration.Email.DefaultFromEmail;
            var source = string.IsNullOrWhiteSpace(fromName) ? fromEmail : $"{fromName} <{fromEmail}>";

            var request = new SendEmailRequest
            {
                Source = source,
                Destination = new Destination { ToAddresses = [toEmail] },
                Message = new Message
                {
                    Subject = new Content(subject),
                    Body = new Body
                    {
                        Text = new Content(text),
                        Html = new Content(html)
                    }
                }
            };

            var response = await ses.SendEmailAsync(request);
            var statusCode = (int)response.HttpStatusCode;
            // Log all details of the SES response for troubleshooting
            logger.LogInformation(
                "SES response: StatusCode={StatusCode}, MessageId={MessageId}, ResponseMetadata={ResponseMetadata}, To={To}",
                statusCode, response.MessageId, response.ResponseMetadata?.RequestId, toEmail);
            if (statusCode >= 200 && statusCode < 300)
                logger.LogInformation("SES email queued to {To}. MessageId={MessageId}", toEmail, response.MessageId);
            else
                logger.LogWarning("SES email send failed: {Status} - {MessageId}. Full response: {@Response}",
                    response.HttpStatusCode, response.MessageId, response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SES email send threw for {To}", toEmail);
            throw;
        }
    }
}