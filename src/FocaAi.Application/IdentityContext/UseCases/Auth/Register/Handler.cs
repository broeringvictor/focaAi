using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.Auth.Register.Contracts;
using FocaAi.Application.Shared.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

// Para IEmailService

namespace FocaAi.Application.IdentityContext.UseCases.Auth.Register;

public class Handler : IRequestHandler<Request, Response>
{
    private const string DefaultRole = "User";
    private readonly IEmailService _emailService;
    private readonly IOptions<IdentityOptions> _identityOptions;
    private readonly IRepository _repository;

    public Handler(
        IRepository repository,
        IEmailService emailService,
        IOptions<IdentityOptions> identityOptions)
    {
        _repository = repository;
        _emailService = emailService;
        _identityOptions = identityOptions;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. Validar se o e-mail já existe (regra de negócio)
        if (await _repository.ExistsByEmailAsync(request.Data.Email, cancellationToken))
            return new Response($"O e-mail '{request.Data.Email}' já está em uso.", 400);

        // 2. Criar a entidade do usuário
        var identityUser = new ExtendIdentityUser
        {
            UserName = request.Data.Email,
            Email = request.Data.Email,
            FullName = request.Data.FullName,
            LastUpdated = DateTime.UtcNow,
            EmailConfirmed = !_identityOptions.Value.SignIn.RequireConfirmedEmail
        };

        // 3. Persistir o usuário usando o repositório
        var success = await _repository.CreateUserAsync(identityUser, request.Data.Password, cancellationToken);
        if (!success)
            return new Response("Ocorreu uma falha ao criar o usuário.", 500);

        // 4. Adicionar o usuário à role padrão
        await _repository.AddToRoleAsync(identityUser, DefaultRole, cancellationToken);

        var message = $"Usuário {identityUser.UserName} registrado com sucesso.";

        // 5. Se necessário, enviar e-mail de confirmação
        if (_identityOptions.Value.SignIn.RequireConfirmedEmail)
        {
            var token = await _repository.GenerateEmailConfirmationTokenAsync(identityUser);
            var emailRequest = new EmailRequest(identityUser, EmailType.ConfirmationEmail, token);
            await _emailService.SendTransactionalEmailAsync(emailRequest);
            message += " Um e-mail de confirmação foi enviado.";
        }

        return new Response(message, 201);
    }
}