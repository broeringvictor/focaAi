using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Contracts;



namespace FocaAi.Infrastructure.IdentityContext.UseCases.User.ResendVerification;
    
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
                    Subject = new Content("FocaAi - Verificação de conta"),
                    Body = new Body
                    {
                        Text = new Content($"Código de verificação: {user.Email.Verification.Code}")
                    }
                }
            };
    
            await amazonSimpleEmailService.SendEmailAsync(request, cancellationToken);
        }
    }