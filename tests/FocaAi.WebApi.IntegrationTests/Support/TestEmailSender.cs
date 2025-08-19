using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace FocaAi.WebApi.IntegrationTests.Support;

public class TestEmailSender(ILogger<TestEmailSender> logger)
    : IEmailSender, Microsoft.AspNetCore.Identity.IEmailSender<ExtendIdentityUser>
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        logger.LogInformation("[TEST NOOP EMAIL] To={To} Subject={Subject}", email, subject);
        return Task.CompletedTask;
    }

    public Task SendConfirmationLinkAsync(ExtendIdentityUser user, string email, string confirmationLink)
        => SendEmailAsync(email, "Confirmation", confirmationLink);

    public Task SendPasswordResetLinkAsync(ExtendIdentityUser user, string email, string resetLink)
        => SendEmailAsync(email, "Reset", resetLink);

    public Task SendPasswordResetCodeAsync(ExtendIdentityUser user, string email, string resetCode)
        => SendEmailAsync(email, "Reset Code", resetCode);
}

