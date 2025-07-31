using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.User;

public class Service : IService
{
    public async Task SendVerificationEmailAsync(Domain.IdentityContext.Entities.User user, CancellationToken cancellationToken)
    {
        var client = new SendGridClient(StringConfiguration.SendGrid.ApiKey);
        var from = new EmailAddress(StringConfiguration.Email.DefaultFromEmail, StringConfiguration.Email.DefaultFromName);
        const string subject = "FocaAi - Verifição de conta";
        var to = new EmailAddress(user.Email, user.FullName);
        var content = $"Código {user.Email.Verification.Code}";
        var msg = MailHelper.CreateSingleEmail(from, to, subject, content, content);
        await client.SendEmailAsync(msg, cancellationToken);
    }
}