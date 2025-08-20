using System.Security.Claims;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Email.RequestConfirmation;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly Contracts.IRepository _repository;
    private readonly IEmailService _emailService;

    public Handler(Contracts.IRepository repository, IEmailService emailService)
    {
        _repository = repository;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Usuário não encontrado.", 400);

        var user = await _repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Invalid credentials supplied.", 400);

        if (await _repository.IsEmailConfirmedAsync(user))
            return new Response("Email address has already been confirmed.", 200);

        var token = await _repository.GenerateEmailConfirmationTokenAsync(user);
        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.ConfirmationEmail, token));

        return new Response("A new confirmation email has been sent - check your Spam folder.", 200);
    }
}
