using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail;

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
        var email = request.Data.Email;
        if (string.IsNullOrWhiteSpace(email))
            return new Response("E-mail é obrigatório.", 400);

        var user = await _repository.FindByEmailAsync(email);

        if (user is not null)
        {
            var token = await _repository.GeneratePasswordResetTokenAsync(user);
            await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.PasswordReset, token));
        }

        return new Response("Se o e-mail estiver associado a uma conta, um token de redefinição foi enviado.", 200);
    }
}