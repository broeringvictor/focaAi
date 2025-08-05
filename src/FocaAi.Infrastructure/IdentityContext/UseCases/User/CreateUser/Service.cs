using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using FocaAi.Domain;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.User.CreateUser;
    
    public class Service : IService
    {
        private readonly IAmazonSimpleEmailService _amazonSimpleEmailService;
        private readonly StringConfiguration.EmailConfiguration _emailConfiguration;
    
        public Service(IAmazonSimpleEmailService amazonSimpleEmailService, StringConfiguration.EmailConfiguration emailConfiguration)
        {
            _amazonSimpleEmailService = amazonSimpleEmailService;
            _emailConfiguration = emailConfiguration;
        }
    
        public async Task SendVerificationEmailAsync(Domain.IdentityContext.Entities.User user, CancellationToken cancellationToken)
        {
            var request = new SendEmailRequest
            {
                Source = _emailConfiguration.DefaultFromEmail,
                Destination = new Destination
                {
                    ToAddresses = new List<string> { user.Email.Address }
                },
                Message = new Message
                {
                    Subject = new Content("FocaAi - Verificação de conta"),
                    Body = new Body
                    {
                        Html = new Content($"<p>Para verificar sua conta, clique no link abaixo:</p><p><a href=\"{StringConfiguration.WebApp.DefaultUrl}/verificar-email/{user.Email.Address}/{user.Email.Verification.Code}\">Verificar Email</a></p>")
                    }
                }
            };
    
            await _amazonSimpleEmailService.SendEmailAsync(request, cancellationToken);
        }
    }