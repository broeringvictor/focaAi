// FocaAi.Domain.SharedContext/Services/IEmailService.cs

using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.Enums;

namespace FocaAi.Domain.SharedContext.UseCases.Contracts;

// DTO para passar os dados necessários para o email
public record EmailRequest(
    ExtendIdentityUser User,
    EmailType EmailType,
    string Token = "" 
);

public interface IEmailService
{
    Task SendTransactionalEmailAsync(EmailRequest request);
}