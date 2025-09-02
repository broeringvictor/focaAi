using System.Security.Claims;
using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.Password.RequestReset.Contracts;
using FocaAi.Application.Shared.Contracts;
using FocaAi.Domain.IdentityContext.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.Password.RequestReset;

public class Handler : IRequestHandler<Command, Response>
{
    private readonly IEmailService _emailService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRepository _repository;

    public Handler(IRepository repository, IJwtTokenService jwtTokenService, IEmailService emailService)
    {
        _repository = repository;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.JwtToken))
            return new Response("JWT token is required.", 400);

        ClaimsPrincipal principal;
        try
        {
            principal = _jwtTokenService.GetPrincipalFromExpiredToken(command.JwtToken);
        }
        catch
        {
            return new Response("JWT Bearer is not valid during password command.", 400);
        }

        var userName = principal?.Identity?.Name;
        if (string.IsNullOrWhiteSpace(userName))
            return new Response("JWT Bearer is not valid during password command.", 400);

        var user = await _repository.FindByNameAsync(userName);
        if (user is null)
            return new Response("Invalid user.", 400);

        var token = await _repository.GeneratePasswordResetTokenAsync(user);

        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.PasswordReset, token));

        return new Response($"A password reset command has been sent to user - {userName}.", 200);
    }
}