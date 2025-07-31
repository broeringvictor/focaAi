using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.User;

public class Service : IService
{
    private readonly ISendGridClient _sendGridClient;
    private readonly StringConfiguration.EmailConfiguration _emailConfiguration;

    public Service(ISendGridClient sendGridClient, StringConfiguration.EmailConfiguration emailConfiguration)
    {
        _sendGridClient = sendGridClient;
        _emailConfiguration = emailConfiguration;
    }

    public async Task SendVerificationEmailAsync(Domain.IdentityContext.Entities.User user, CancellationToken cancellationToken)
    {
        var from = new EmailAddress(_emailConfiguration.DefaultFromEmail, _emailConfiguration.DefaultFromName);
        const string subject = "FocaAi - Verifição de conta";
        var to = new EmailAddress(user.Email, user.FullName);
        var content = $"Código {user.Email.Verification.Code}";
        var msg = MailHelper.CreateSingleEmail(from, to, subject, content, content);
        await _sendGridClient.SendEmailAsync(msg, cancellationToken);
    }
}