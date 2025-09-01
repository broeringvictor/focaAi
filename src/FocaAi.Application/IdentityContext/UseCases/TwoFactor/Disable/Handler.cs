using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.TwoFactor.Disable.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.Disable;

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

        var result = await _repository.SetTwoFactorEnabledAsync(user, false);
        if (!result.Succeeded)
            return new Response(string.Join("\n", result.Errors.Select(e => e.Description)), 400);

        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user,
            EmailType.TwoFactorAuthenticationDisabled));
        return new Response("Autenticação de dois fatores desabilitada.", 200);
    }
}