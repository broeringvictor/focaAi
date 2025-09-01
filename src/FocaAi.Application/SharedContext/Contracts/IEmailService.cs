// FocaAi.Domain.SharedContext/Services/IEmailService.cs

using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.Shared.Contracts;


public record EmailRequest(
    ExtendIdentityUser User,
    EmailType EmailType,
    string Token = ""
);

public interface IEmailService
{
    Task SendTransactionalEmailAsync(EmailRequest request);
}