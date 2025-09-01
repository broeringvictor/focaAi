using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IEmailService _emailService;
    private readonly IRepository _repository;

    public Handler(IRepository repository, IEmailService emailService)
    {
        _repository = repository;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Nome de usuário é obrigatório.", 400);

        var user = await _repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Usuário não encontrado.", 404);

        var providers = await _repository.GetValidTwoFactorProvidersAsync(user);
        if (!providers.Contains(TokenOptions.DefaultEmailProvider))
            return new Response("Provedor de 2FA por e-mail não está configurado para este usuário.", 400);

        var code = await _repository.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);
        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.TwoFactorAuthenticationLogin,
            code));
        return new Response("Código 2FA enviado por e-mail.", 200);
    }
}