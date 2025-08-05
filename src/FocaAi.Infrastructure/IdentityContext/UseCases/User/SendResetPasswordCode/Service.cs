using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts;


namespace FocaAi.Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode;
    
    public class Service(
        IAmazonSimpleEmailService amazonSimpleEmailService,
        StringConfiguration.EmailConfiguration emailConfiguration)
        : IService
    {
        public async Task SendVerificationEmailAsync(Domain.IdentityContext.Entities.User user, CancellationToken cancellationToken)
        {
            var request = new SendEmailRequest
            {
                Source = emailConfiguration.DefaultFromEmail,
                Destination = new Destination
                {
                    ToAddresses = new List<string> { user.Email.Address }
                },
                Message = new Message
                {
                    Subject = new Content("FocaAi - Código de recuperação de conta"),
                    Body = new Body
                    {
                        Html = new Content($"<p>Para verificar sua conta, clique no link abaixo:</p><p><a href=\"{StringConfiguration.WebApp.DefaultUrl}/verificar-email/{user.Email.Address}/{user.Email.Verification.Code}\">Verificar Email</a></p>")
                    }
                }
            };
    
            await amazonSimpleEmailService.SendEmailAsync(request, cancellationToken);
        }
    }