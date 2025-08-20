using System.Security.Claims;
using FocaAi.Domain.IdentityContext.Enums;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Password.RequestReset.Contracts;
using FocaAi.Domain.SharedContext.UseCases.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Password.RequestReset;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _repository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;

    public Handler(IRepository repository, IJwtTokenService jwtTokenService, IEmailService emailService)
    {
        _repository = repository;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.JwtToken))
            return new Response("JWT token is required.", 400);

        ClaimsPrincipal principal;
        try
        {
            principal = _jwtTokenService.GetPrincipalFromExpiredToken(request.JwtToken);
        }
        catch
        {
            return new Response("JWT Bearer is not valid during password request.", 400);
        }

        var userName = principal?.Identity?.Name;
        if (string.IsNullOrWhiteSpace(userName))
            return new Response("JWT Bearer is not valid during password request.", 400);

        var user = await _repository.FindByNameAsync(userName);
        if (user is null)
            return new Response("Invalid user.", 400);

        var token = await _repository.GeneratePasswordResetTokenAsync(user);

        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.PasswordReset, token));

        return new Response($"A password reset request has been sent to user - {userName}.", 200);
    }
}

