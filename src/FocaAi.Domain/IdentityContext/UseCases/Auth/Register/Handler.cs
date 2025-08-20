using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.UseCases.Contracts; // Para IEmailService
using FocaAi.Domain.IdentityContext.UseCases.Auth.Register.Contracts;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _repository;
    private readonly IEmailService _emailService;
    private readonly IOptions<IdentityOptions> _identityOptions;
    private const string DefaultRole = "User";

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
            var emailRequest = new EmailRequest(identityUser, Enums.EmailType.ConfirmationEmail, token);
            await _emailService.SendTransactionalEmailAsync(emailRequest);
            message += " Um e-mail de confirmação foi enviado.";
        }
        
        return new Response(message, 201);
    }
}