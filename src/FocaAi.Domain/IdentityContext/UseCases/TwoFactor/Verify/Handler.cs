using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Contracts;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify;

public class Handler : IRequestHandler<FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Request, FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Response>
{
    private readonly IRepository _repository;
    private readonly IEmailService _emailService;

    public Handler(IRepository repository, IEmailService emailService)
    {
        _repository = repository;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Nome de usuário é obrigatório.", 400);
        if (string.IsNullOrWhiteSpace(request.VerificationCode))
            return new Response("Código de verificação é obrigatório.", 400);

        var user = await _repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Usuário não encontrado.", 404);

        var isValid = await _repository.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider, request.VerificationCode);
        if (!isValid)
            return new Response("Código inválido ou expirado.", 400);

        var result = await _repository.SetTwoFactorEnabledAsync(user, true);
        if (!result.Succeeded)
            return new Response(string.Join("\n", result.Errors.Select(e => e.Description)), 400);

        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.TwoFactorAuthenticationEnabled));
        return new Response("Autenticação de dois fatores habilitada.", 200);
    }
}
